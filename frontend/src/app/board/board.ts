import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CdkDragDrop, CdkDrag, CdkDropList, CdkDropListGroup } from '@angular/cdk/drag-drop';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar } from '@angular/material/snack-bar';
import { TicketsService } from '../tickets/services/tickets.service';
import {
  Ticket,
  TICKET_TYPES,
  TicketState,
  stateLabel,
} from '../tickets/models/ticket.model';
import { TeamsService } from '../teams/services/teams.service';
import { Team } from '../teams/models/team.model';
import { EpicsService } from '../epics/services/epics.service';
import { Epic } from '../epics/models/epic.model';
import { TeamContextService } from '../core/services/team-context.service';

interface Column {
  state: TicketState;
  label: string;
}

const COLUMNS: Column[] = (['Backlog', 'Todo', 'InProgress', 'InReview', 'Done'] as TicketState[]).map(
  (state) => ({ state, label: stateLabel(state) }),
);

@Component({
  selector: 'app-board',
  imports: [
    RouterLink,
    CdkDropListGroup,
    CdkDropList,
    CdkDrag,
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
  private readonly teamsService = inject(TeamsService);
  private readonly epicsService = inject(EpicsService);
  private readonly teamContext = inject(TeamContextService);
  private readonly snackBar = inject(MatSnackBar);

  readonly columns = COLUMNS;
  readonly types = TICKET_TYPES;

  readonly teams = signal<Team[]>([]);
  readonly tickets = signal<Ticket[]>([]);
  readonly epics = signal<Epic[]>([]);
  readonly loading = signal(false);
  readonly loadError = signal(false);

  readonly selectedTeamId = this.teamContext.selectedTeamId;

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

  readonly visibleCount = computed(() => this.filtered().length);

  ngOnInit(): void {
    this.teamsService.getAll().subscribe({
      next: (teams) => {
        this.teams.set(teams);
        const current = this.selectedTeamId();
        const valid = current && teams.some((t) => t.id === current);
        const teamId = valid ? current : (teams[0]?.id ?? null);
        this.teamContext.setTeam(teamId);
        if (teamId) this.loadBoard(teamId);
      },
      error: () => this.loadError.set(true),
    });
  }

  onTeamChange(teamId: string): void {
    this.teamContext.setTeam(teamId);
    this.epicFilter.set('');
    this.loadBoard(teamId);
  }

  private loadBoard(teamId: string): void {
    this.loading.set(true);
    this.loadError.set(false);
    this.epicsService.getAll(teamId).subscribe({
      next: (epics) => this.epics.set(epics),
      error: () => this.epics.set([]),
    });
    this.ticketsService.list({ teamId }).subscribe({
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

  epicName(epicId: string | null): string | null {
    if (!epicId) return null;
    return this.epics().find((e) => e.id === epicId)?.name ?? null;
  }

  clearFilters(): void {
    this.typeFilter.set('');
    this.epicFilter.set('');
    this.titleQuery.set('');
  }

  drop(event: CdkDragDrop<TicketState>, targetState: TicketState): void {
    const ticket = event.item.data as Ticket;
    if (ticket.state === targetState) return;
    const previousState = ticket.state;
    this.setTicketState(ticket.id, targetState);
    this.ticketsService.patchState(ticket.id, targetState).subscribe({
      error: () => {
        this.setTicketState(ticket.id, previousState);
        this.snackBar.open('Could not move the ticket. Reverted.', 'Dismiss', { duration: 4000 });
      },
    });
  }

  private setTicketState(id: string, state: TicketState): void {
    this.tickets.update((list) => list.map((t) => (t.id === id ? { ...t, state } : t)));
  }
}
