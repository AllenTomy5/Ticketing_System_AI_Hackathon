import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatListModule } from '@angular/material/list';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { TicketsService } from '../services/tickets.service';
import { Ticket } from '../models/ticket.model';

@Component({
  selector: 'app-tickets-list',
  imports: [
    RouterLink,
    MatToolbarModule,
    MatButtonModule,
    MatListModule,
    MatCardModule,
    MatChipsModule,
    MatProgressSpinnerModule,
  ],
  templateUrl: './tickets-list.html',
  styleUrl: './tickets-list.scss',
})
export class TicketsListComponent implements OnInit {
  private readonly ticketsService = inject(TicketsService);
  private readonly route = inject(ActivatedRoute);

  readonly teamId = this.route.snapshot.paramMap.get('teamId')!;
  readonly tickets = signal<Ticket[]>([]);
  readonly loading = signal(false);
  readonly loadError = signal(false);

  ngOnInit(): void {
    this.load();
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
}
