import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatListModule } from '@angular/material/list';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { TeamsService } from '../../teams/services/teams.service';
import { Team } from '../../teams/models/team.model';
import { EpicsService } from '../../epics/services/epics.service';
import { Epic } from '../../epics/models/epic.model';
import { TicketsService } from '../services/tickets.service';
import { CommentsService } from '../services/comments.service';
import { Comment } from '../models/comment.model';
import { TICKET_STATES, TICKET_TYPES, TicketState, TicketType } from '../models/ticket.model';
import {
  ConfirmDialogComponent,
  ConfirmDialogData,
} from '../../shared/confirm-dialog/confirm-dialog';

@Component({
  selector: 'app-ticket-form',
  imports: [
    DatePipe,
    RouterLink,
    ReactiveFormsModule,
    MatToolbarModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatProgressBarModule,
    MatDialogModule,
    MatListModule,
  ],
  templateUrl: './ticket-form.html',
  styleUrl: './ticket-form.scss',
})
export class TicketFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly teamsService = inject(TeamsService);
  private readonly epicsService = inject(EpicsService);
  private readonly ticketsService = inject(TicketsService);
  private readonly commentsService = inject(CommentsService);
  private readonly dialog = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);

  readonly routeTeamId = this.route.snapshot.paramMap.get('teamId')!;
  readonly ticketId = this.route.snapshot.paramMap.get('ticketId');
  readonly isEdit = this.ticketId !== null && this.ticketId !== 'new';

  readonly types = TICKET_TYPES;
  readonly states = TICKET_STATES;
  readonly teams = signal<Team[]>([]);
  readonly epics = signal<Epic[]>([]);
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly createdAt = signal<string | null>(null);
  readonly modifiedAt = signal<string | null>(null);
  readonly comments = signal<Comment[]>([]);
  readonly commentSubmitting = signal(false);

  readonly commentForm = this.fb.nonNullable.group({
    body: ['', [Validators.required, Validators.maxLength(4000)]],
  });

  readonly form = this.fb.nonNullable.group({
    teamId: [this.routeTeamId, Validators.required],
    epicId: this.fb.control<string | null>(null),
    title: ['', [Validators.required, Validators.maxLength(200)]],
    description: this.fb.nonNullable.control<string>(''),
    type: this.fb.nonNullable.control<TicketType>('Task', Validators.required),
    state: this.fb.nonNullable.control<TicketState>('Backlog', Validators.required),
  });

  ngOnInit(): void {
    this.teamsService.getAll().subscribe({
      next: (teams) => this.teams.set(teams),
      error: () => this.snackBar.open('Failed to load teams.', 'Dismiss', { duration: 4000 }),
    });

    // When the team changes, the current epic is no longer valid.
    this.form.controls.teamId.valueChanges.subscribe((teamId) => {
      this.form.controls.epicId.setValue(null);
      this.loadEpics(teamId);
    });

    if (this.isEdit) {
      this.ticketsService.getById(this.ticketId!).subscribe({
        next: (ticket) => {
          this.form.patchValue({
            teamId: ticket.teamId,
            epicId: ticket.epicId,
            title: ticket.title,
            description: ticket.description ?? '',
            type: ticket.type,
            state: ticket.state,
          });
          this.createdAt.set(ticket.createdAt);
          this.modifiedAt.set(ticket.modifiedAt);
          // Load this team's epics without wiping the just-set selection.
          this.loadEpics(ticket.teamId, ticket.epicId);
          this.loadComments();
          this.loading.set(false);
        },
        error: () => {
          this.snackBar.open('Ticket not found.', 'Dismiss', { duration: 4000 });
          this.router.navigate(['/teams', this.routeTeamId, 'tickets']);
        },
      });
    } else {
      this.loadEpics(this.routeTeamId);
      this.loading.set(false);
    }
  }

  private loadEpics(teamId: string, keepEpicId: string | null = null): void {
    if (!teamId) {
      this.epics.set([]);
      return;
    }
    this.epicsService.getAll(teamId).subscribe({
      next: (epics) => {
        this.epics.set(epics);
        if (keepEpicId) this.form.controls.epicId.setValue(keepEpicId);
      },
      error: () => this.epics.set([]),
    });
  }

  save(): void {
    if (this.form.invalid || this.saving()) {
      this.form.markAllAsTouched();
      return;
    }
    this.saving.set(true);

    const v = this.form.getRawValue();
    const payload = {
      teamId: v.teamId,
      epicId: v.epicId,
      title: v.title.trim(),
      description: v.description.trim() ? v.description.trim() : null,
      type: v.type,
      state: v.state,
    };

    const request$ = this.isEdit
      ? this.ticketsService.update(this.ticketId!, payload)
      : this.ticketsService.create(payload);

    request$.subscribe({
      next: (ticket) => {
        this.snackBar.open(this.isEdit ? 'Ticket saved.' : 'Ticket created.', 'Dismiss', {
          duration: 3000,
        });
        this.router.navigate(['/teams', ticket.teamId, 'tickets']);
      },
      error: (err: HttpErrorResponse) => {
        this.saving.set(false);
        const message =
          err.status === 400
            ? (err.error?.message ?? 'Please check the fields and try again.')
            : 'Something went wrong. Please try again.';
        this.snackBar.open(message, 'Dismiss', { duration: 5000 });
      },
    });
  }

  private loadComments(): void {
    if (!this.isEdit) return;
    this.commentsService.getForTicket(this.ticketId!).subscribe({
      next: (comments) => this.comments.set(comments),
      error: () => this.snackBar.open('Failed to load comments.', 'Dismiss', { duration: 4000 }),
    });
  }

  addComment(): void {
    if (this.commentForm.invalid || this.commentSubmitting()) {
      this.commentForm.markAllAsTouched();
      return;
    }
    this.commentSubmitting.set(true);
    const body = this.commentForm.getRawValue().body.trim();
    this.commentsService.add(this.ticketId!, body).subscribe({
      next: () => {
        this.commentForm.reset({ body: '' });
        this.commentSubmitting.set(false);
        this.loadComments();
      },
      error: () => {
        this.commentSubmitting.set(false);
        this.snackBar.open('Failed to add comment.', 'Dismiss', { duration: 4000 });
      },
    });
  }

  confirmDelete(): void {
    if (!this.isEdit) return;
    const ref = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete ticket',
        message: 'Delete this ticket? This cannot be undone.',
        confirmText: 'Delete',
      } satisfies ConfirmDialogData,
    });
    ref.afterClosed().subscribe((confirmed: boolean) => {
      if (!confirmed) return;
      this.ticketsService.delete(this.ticketId!).subscribe({
        next: () => {
          this.snackBar.open('Ticket deleted.', 'Dismiss', { duration: 3000 });
          this.router.navigate(['/teams', this.routeTeamId, 'tickets']);
        },
        error: () => this.snackBar.open('Failed to delete ticket.', 'Dismiss', { duration: 4000 }),
      });
    });
  }
}
