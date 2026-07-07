import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import {
  CdkDragDrop,
  CdkDrag,
  CdkDropList,
  CdkDropListGroup,
} from '@angular/cdk/drag-drop';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar } from '@angular/material/snack-bar';
import { TicketsService } from '../tickets/services/tickets.service';
import { Ticket, TICKET_STATES, TICKET_TYPES, TicketState } from '../tickets/models/ticket.model';
import { EpicsService } from '../epics/services/epics.service';
import { Epic } from '../epics/models/epic.model';

interface Column {
  state: TicketState;
  label: string;
}

const COLUMNS: Column[] = [
  { state: 'Backlog', label: 'Backlog' },
  { state: 'Todo', label: 'To Do' },
  { state: 'InProgress', label: 'In Progress' },
  { state: 'InReview', label: 'In Review' },
  { state: 'Done', label: 'Done' },
];

@Component({
  selector: 'app-board',
  imports: [
    RouterLink,
    CdkDropListGroup,
    CdkDropList,
    CdkDrag,
    MatToolbarModule,
    MatButtonModule,
    MatCardModule,
    MatChipsModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatProgressSpinnerModule,
  ],
  templateUrl: './board.html',
  styleUrl: './board.scss',
})
export class BoardComponent implements OnInit {
  private readonly ticketsService = inject(TicketsService);
  private readonly epicsService = inject(EpicsService);
  private readonly route = inject(ActivatedRoute);
  private readonly snackBar = inject(MatSnackBar);

  readonly teamId = this.route.snapshot.paramMap.get('teamId')!;
  readonly columns = COLUMNS;
  readonly types = TICKET_TYPES;

  readonly tickets = signal<Ticket[]>([]);
  readonly epics = signal<Epic[]>([]);
  readonly loading = signal(false);
  readonly loadError = signal(false);

  // Filters
  readonly typeFilter = signal<string>('');
  readonly epicFilter = signal<string>('');
  readonly titleQuery = signal<string>('');

  private readonly filtered = computed(() => {
    const type = this.typeFilter();
    const epic = this.epicFilter();
    const q = this.titleQuery().trim().toLowerCase();
    return this.tickets().filter(
      (t) =>
        (!type || t.type === type) &&
        (!epic || t.epicId === epic) &&
        (!q || t.title.toLowerCase().includes(q)),
    );
  });

  ngOnInit(): void {
    this.load();
    this.epicsService.getAll(this.teamId).subscribe({
      next: (epics) => this.epics.set(epics),
      error: () => this.epics.set([]),
    });
  }

  load(): void {
    this.loading.set(true);
    this.loadError.set(false);
    this.ticketsService.list({ teamId: this.teamId }).subscribe({
      next: (tickets) => {
        this.tickets.set(tickets);
        this.loading.set(false);
      },
      error: () => {
        this.loadError.set(true);
        this.loading.set(false);
      },
    });
  }

  ticketsFor(state: TicketState): Ticket[] {
    return this.filtered().filter((t) => t.state === state);
  }

  dropListIds = COLUMNS.map((c) => `col-${c.state}`);

  drop(event: CdkDragDrop<TicketState>, targetState: TicketState): void {
    const ticket = event.item.data as Ticket;
    if (ticket.state === targetState) {
      return; // dropped back in the same column — nothing to persist
    }

    const previousState = ticket.state;

    // Optimistic move.
    this.setTicketState(ticket.id, targetState);

    this.ticketsService.patchState(ticket.id, targetState).subscribe({
      error: () => {
        // Snap back and inform the user.
        this.setTicketState(ticket.id, previousState);
        this.snackBar.open('Could not move the ticket. Reverted.', 'Dismiss', { duration: 4000 });
      },
    });
  }

  private setTicketState(id: string, state: TicketState): void {
    this.tickets.update((list) => list.map((t) => (t.id === id ? { ...t, state } : t)));
  }

  onTypeFilter(value: string): void {
    this.typeFilter.set(value);
  }

  onEpicFilter(value: string): void {
    this.epicFilter.set(value);
  }

  onTitleQuery(value: string): void {
    this.titleQuery.set(value);
  }
}
