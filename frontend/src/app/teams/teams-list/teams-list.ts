import { Component, OnInit, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatListModule } from '@angular/material/list';
import { MatCardModule } from '@angular/material/card';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { AuthService } from '../../core/services/auth.service';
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
    RouterLink,
    MatToolbarModule,
    MatButtonModule,
    MatListModule,
    MatCardModule,
    MatProgressSpinnerModule,
    MatDialogModule,
  ],
  templateUrl: './teams-list.html',
  styleUrl: './teams-list.scss',
})
export class TeamsListComponent implements OnInit {
  private readonly teamsService = inject(TeamsService);
  private readonly auth = inject(AuthService);
  private readonly dialog = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);
  private readonly router = inject(Router);

  readonly teams = signal<Team[]>([]);
  readonly loading = signal(false);
  readonly loadError = signal(false);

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

  openCreate(): void {
    const ref = this.dialog.open(TeamDialogComponent, {
      data: {} satisfies TeamDialogData,
    });
    ref.afterClosed().subscribe((name: string | null) => {
      if (!name) return;
      this.teamsService.create(name).subscribe({
        next: () => {
          this.snackBar.open('Team created.', 'Dismiss', { duration: 3000 });
          this.load();
        },
        error: (err: HttpErrorResponse) => this.handleWriteError(err),
      });
    });
  }

  openEdit(team: Team): void {
    const ref = this.dialog.open(TeamDialogComponent, {
      data: { team } satisfies TeamDialogData,
    });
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

  logout(): void {
    this.auth.logout().subscribe({
      next: () => this.router.navigate(['/login']),
      error: () => this.router.navigate(['/login']),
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
