import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatListModule } from '@angular/material/list';
import { MatCardModule } from '@angular/material/card';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { EpicsService } from '../services/epics.service';
import { Epic } from '../models/epic.model';
import { EpicDialogComponent, EpicDialogData } from '../epic-dialog/epic-dialog';
import {
  ConfirmDialogComponent,
  ConfirmDialogData,
} from '../../shared/confirm-dialog/confirm-dialog';

@Component({
  selector: 'app-epics-list',
  imports: [
    RouterLink,
    MatToolbarModule,
    MatButtonModule,
    MatListModule,
    MatCardModule,
    MatProgressSpinnerModule,
    MatDialogModule,
  ],
  templateUrl: './epics-list.html',
  styleUrl: './epics-list.scss',
})
export class EpicsListComponent implements OnInit {
  private readonly epicsService = inject(EpicsService);
  private readonly route = inject(ActivatedRoute);
  private readonly dialog = inject(MatDialog);
  private readonly snackBar = inject(MatSnackBar);

  readonly teamId = this.route.snapshot.paramMap.get('teamId')!;
  readonly epics = signal<Epic[]>([]);
  readonly loading = signal(false);
  readonly loadError = signal(false);

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.loadError.set(false);
    this.epicsService.getAll(this.teamId).subscribe({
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

  openCreate(): void {
    const ref = this.dialog.open(EpicDialogComponent, { data: {} satisfies EpicDialogData });
    ref.afterClosed().subscribe((name: string | null) => {
      if (!name) return;
      this.epicsService.create(this.teamId, name).subscribe({
        next: () => {
          this.snackBar.open('Epic created.', 'Dismiss', { duration: 3000 });
          this.load();
        },
        error: (err: HttpErrorResponse) => this.handleWriteError(err),
      });
    });
  }

  openEdit(epic: Epic): void {
    const ref = this.dialog.open(EpicDialogComponent, {
      data: { epic } satisfies EpicDialogData,
    });
    ref.afterClosed().subscribe((name: string | null) => {
      if (!name || name === epic.name) return;
      this.epicsService.update(this.teamId, epic.id, name).subscribe({
        next: () => {
          this.snackBar.open('Epic updated.', 'Dismiss', { duration: 3000 });
          this.load();
        },
        error: (err: HttpErrorResponse) => this.handleWriteError(err),
      });
    });
  }

  confirmDelete(epic: Epic): void {
    const ref = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: 'Delete epic',
        message: `Delete epic "${epic.name}"? This cannot be undone.`,
        confirmText: 'Delete',
      } satisfies ConfirmDialogData,
    });
    ref.afterClosed().subscribe((confirmed: boolean) => {
      if (!confirmed) return;
      this.epicsService.delete(this.teamId, epic.id).subscribe({
        next: () => {
          this.snackBar.open('Epic deleted.', 'Dismiss', { duration: 3000 });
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
