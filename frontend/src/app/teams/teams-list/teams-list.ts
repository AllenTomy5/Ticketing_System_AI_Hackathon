import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { TeamsService } from '../services/teams.service';
import { Team } from '../models/team.model';
import { TeamDialogComponent, TeamDialogData } from '../team-dialog/team-dialog';
import {
  ConfirmDialogComponent,
  ConfirmDialogData,
} from '../../shared/confirm-dialog/confirm-dialog';

@Component({
  selector: 'app-teams-list',
  imports: [
    DatePipe,
    ReactiveFormsModule,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressSpinnerModule,
    MatDialogModule,
  ],
  templateUrl: './teams-list.html',
  styleUrl: './teams-list.scss',
})
export class TeamsListComponent implements OnInit {
  private readonly teamsService = inject(TeamsService);
  private readonly dialog = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);

  readonly teams = signal<Team[]>([]);
  readonly loading = signal(false);
  readonly loadError = signal(false);
  readonly showCreate = signal(false);
  readonly creating = signal(false);
  readonly nameControl = new FormControl('', {
    nonNullable: true,
    validators: [Validators.required, Validators.maxLength(100)],
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.loadError.set(false);
    this.teamsService.getAll().subscribe({
      next: (teams) => {
        this.teams.set(teams);
        this.loading.set(false);
      },
      error: () => {
        this.loadError.set(true);
        this.loading.set(false);
      },
    });
  }

  canDelete(team: Team): boolean {
    return team.ticketCount === 0 && team.epicCount === 0;
  }

  toggleCreate(): void {
    this.showCreate.update((v) => !v);
    this.nameControl.reset('');
  }

  submitCreate(): void {
    if (this.nameControl.invalid || this.creating()) {
      this.nameControl.markAsTouched();
      return;
    }
    this.creating.set(true);
    this.teamsService.create(this.nameControl.value.trim()).subscribe({
      next: () => {
        this.creating.set(false);
        this.showCreate.set(false);
        this.nameControl.reset('');
        this.snackBar.open('Team created.', 'Dismiss', { duration: 3000 });
        this.load();
      },
      error: (err: HttpErrorResponse) => {
        this.creating.set(false);
        this.handleWriteError(err);
      },
    });
  }

  openEdit(team: Team): void {
    const ref = this.dialog.open(TeamDialogComponent, { data: { team } satisfies TeamDialogData });
    ref.afterClosed().subscribe((name: string | null) => {
      if (!name || name === team.name) return;
      this.teamsService.update(team.id, name).subscribe({
        next: () => {
          this.snackBar.open('Team updated.', 'Dismiss', { duration: 3000 });
          this.load();
        },
        error: (err: HttpErrorResponse) => this.handleWriteError(err),
      });
    });
  }

  confirmDelete(team: Team): void {
    if (!this.canDelete(team)) return;
    const ref = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete team',
        message: `Delete team "${team.name}"? This cannot be undone.`,
        confirmText: 'Delete',
      } satisfies ConfirmDialogData,
    });
    ref.afterClosed().subscribe((confirmed: boolean) => {
      if (!confirmed) return;
      this.teamsService.delete(team.id).subscribe({
        next: () => {
          this.snackBar.open('Team deleted.', 'Dismiss', { duration: 3000 });
          this.load();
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
