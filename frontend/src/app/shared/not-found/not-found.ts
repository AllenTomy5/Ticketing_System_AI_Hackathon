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
        <h1>404</h1>
        <p>That page doesn't exist.</p>
        <a mat-raised-button color="primary" routerLink="/teams">Back to teams</a>
      </mat-card>
    </div>
  `,
  styles: `
    .nf-page {
      min-height: 100dvh;
      display: flex;
      align-items: center;
      justify-content: center;
      padding: 1rem;
    }
    .nf-card {
      text-align: center;
      padding: 2rem 3rem;
    }
    h1 {
      margin: 0;
      font-size: 3.5rem;
      background: linear-gradient(90deg, #60a5fa 0%, #c084fc 100%);
      -webkit-background-clip: text;
      background-clip: text;
      color: transparent;
    }
    p {
      margin: 0.5rem 0 1.5rem;
      color: var(--mat-sys-on-surface-variant);
    }
  `,
})
export class NotFoundComponent {}
