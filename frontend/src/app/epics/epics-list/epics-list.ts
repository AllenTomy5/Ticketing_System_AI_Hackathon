import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { EpicsService } from '../services/epics.service';
import { Epic } from '../models/epic.model';
import { TeamsService } from '../../teams/services/teams.service';
import { Team } from '../../teams/models/team.model';
import { TeamContextService } from '../../core/services/team-context.service';
import {
  ConfirmDialogComponent,
  ConfirmDialogData,
} from '../../shared/confirm-dialog/confirm-dialog';

type PanelMode = 'closed' | 'create' | 'edit';

@Component({
  selector: 'app-epics-list',
  imports: [
    DatePipe,
    ReactiveFormsModule,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatProgressSpinnerModule,
    MatDialogModule,
  ],
  templateUrl: './epics-list.html',
  styleUrl: './epics-list.scss',
})
export class EpicsListComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly epicsService = inject(EpicsService);
  private readonly teamsService = inject(TeamsService);
  private readonly teamContext = inject(TeamContextService);
  private readonly dialog = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);

  readonly teams = signal<Team[]>([]);
  readonly epics = signal<Epic[]>([]);
  readonly loading = signal(false);
  readonly loadError = signal(false);
  readonly selectedTeamId = this.teamContext.selectedTeamId;

  readonly panelMode = signal<PanelMode>('closed');
  private editingId: string | null = null;
  readonly saving = signal(false);

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    description: this.fb.nonNullable.control<string>(''),
  });

  ngOnInit(): void {
    this.teamsService.getAll().subscribe({
      next: (teams) => {
        this.teams.set(teams);
        const current = this.selectedTeamId();
        const valid = current && teams.some((t) => t.id === current);
        const teamId = valid ? current : (teams[0]?.id ?? null);
        this.teamContext.setTeam(teamId);
        if (teamId) this.loadEpics(teamId);
      },
      error: () => this.loadError.set(true),
    });
  }

  onTeamChange(teamId: string): void {
    this.teamContext.setTeam(teamId);
    this.panelMode.set('closed');
    this.loadEpics(teamId);
  }

  private loadEpics(teamId: string): void {
    this.loading.set(true);
    this.loadError.set(false);
    this.epicsService.getAll(teamId).subscribe({
      next: (epics) => {
        this.epics.set(epics);
        this.loading.set(false);
      },
      error: () => {
        this.loadError.set(true);
        this.loading.set(false);
      },
    });
  }

  canDelete(epic: Epic): boolean {
    return epic.ticketCount === 0;
  }

  openCreate(): void {
    this.editingId = null;
    this.form.reset({ name: '', description: '' });
    this.panelMode.set('create');
  }

  openEdit(epic: Epic): void {
    this.editingId = epic.id;
    this.form.reset({ name: epic.name, description: epic.description ?? '' });
    this.panelMode.set('edit');
  }

  cancelPanel(): void {
    this.panelMode.set('closed');
  }

  save(): void {
    const teamId = this.selectedTeamId();
    if (!teamId || this.form.invalid || this.saving()) {
      this.form.markAllAsTouched();
      return;
    }
    this.saving.set(true);
    const { name, description } = this.form.getRawValue();
    const desc = description.trim() ? description.trim() : null;
    const req =
      this.panelMode() === 'edit' && this.editingId
        ? this.epicsService.update(teamId, this.editingId, name.trim(), desc)
        : this.epicsService.create(teamId, name.trim(), desc);
    req.subscribe({
      next: () => {
        this.saving.set(false);
        this.panelMode.set('closed');
        this.snackBar.open('Epic saved.', 'Dismiss', { duration: 3000 });
        this.loadEpics(teamId);
      },
      error: (err: HttpErrorResponse) => {
        this.saving.set(false);
        this.handleWriteError(err);
      },
    });
  }

  confirmDelete(epic: Epic): void {
    if (!this.canDelete(epic)) return;
    const teamId = this.selectedTeamId();
    if (!teamId) return;
    const ref = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete epic',
        message: `Delete epic "${epic.name}"? This cannot be undone.`,
        confirmText: 'Delete',
      } satisfies ConfirmDialogData,
    });
    ref.afterClosed().subscribe((confirmed: boolean) => {
      if (!confirmed) return;
      this.epicsService.delete(teamId, epic.id).subscribe({
        next: () => {
          this.snackBar.open('Epic deleted.', 'Dismiss', { duration: 3000 });
          this.loadEpics(teamId);
        },
        error: (err: HttpErrorResponse) => this.handleWriteError(err),
      });
    });
  }

  private handleWriteError(err: HttpErrorResponse): void {
    const message =
      err.status === 409
        ? (err.error?.message ?? 'That action conflicts with existing data.')
        : 'Something went wrong. Please try again.';
    this.snackBar.open(message, 'Dismiss', { duration: 5000 });
  }
}
