import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Ticket, TicketPayload } from '../models/ticket.model';

export interface TicketFilters {
  teamId?: string;
  epicId?: string;
  state?: string;
  type?: string;
}

@Injectable({ providedIn: 'root' })
export class TicketsService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/api/tickets`;

  list(filters: TicketFilters = {}): Observable<Ticket[]> {
    let params = new HttpParams();
    for (const [key, value] of Object.entries(filters)) {
      if (value) params = params.set(key, value);
    }
    return this.http.get<Ticket[]>(this.base, { params });
  }

  getById(id: string): Observable<Ticket> {
    return this.http.get<Ticket>(`${this.base}/${id}`);
  }

  create(payload: TicketPayload): Observable<Ticket> {
    return this.http.post<Ticket>(this.base, payload);
  }

  update(id: string, payload: TicketPayload): Observable<Ticket> {
    return this.http.put<Ticket>(`${this.base}/${id}`, payload);
  }

  /** Fast state-only update for the Kanban board's drag-and-drop. */
  patchState(id: string, state: string): Observable<Ticket> {
    return this.http.patch<Ticket>(`${this.base}/${id}/state`, { state });
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
