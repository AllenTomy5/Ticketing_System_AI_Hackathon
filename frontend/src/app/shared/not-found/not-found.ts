import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-not-found',
  imports: [RouterLink, MatButtonModule, MatCardModule],
  template: `
    <div class="nf-page">
      <mat-card class="nf-card">
        <h1 aria-hidden="true">404</h1>
        <p class="headline">Page not found</p>
        <p class="detail">The page you're looking for doesn't exist or was moved.</p>
        <div class="actions">
          <a mat-stroked-button routerLink="/teams">Teams</a>
          <a mat-flat-button color="primary" routerLink="/board">Back to board</a>
        </div>
      </mat-card>
    </div>
  `,
  styles: `
    .nf-page {
      min-height: 100dvh;
      display: flex;
      align-items: center;
      justify-content: center;
      padding: 1.5rem;
    }
    .nf-card {
      text-align: center;
      padding: 2.5rem 3.5rem;
      animation: app-rise 0.35s var(--app-ease);
    }
    h1 {
      margin: 0;
      font-size: 4rem;
      font-weight: 800;
      line-height: 1;
      background: var(--app-gradient);
      -webkit-background-clip: text;
      background-clip: text;
      color: transparent;
    }
    .headline {
      margin: 0.75rem 0 0.25rem;
      font-size: 1.1rem;
      font-weight: 700;
    }
    .detail {
      margin: 0 0 1.5rem;
      color: var(--app-text-muted);
      font-size: 0.9rem;
    }
    .actions {
      display: flex;
      gap: 0.5rem;
      justify-content: center;
    }
  `,
})
export class NotFoundComponent {}
