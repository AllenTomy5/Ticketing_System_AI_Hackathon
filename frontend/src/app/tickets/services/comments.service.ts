import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Comment } from '../models/comment.model';

@Injectable({ providedIn: 'root' })
export class CommentsService {
  private readonly http = inject(HttpClient);

  private base(ticketId: string): string {
    return `${environment.apiBaseUrl}/api/tickets/${ticketId}/comments`;
  }

  getForTicket(ticketId: string): Observable<Comment[]> {
    return this.http.get<Comment[]>(this.base(ticketId));
  }

  add(ticketId: string, body: string): Observable<Comment> {
    return this.http.post<Comment>(this.base(ticketId), { body });
  }
}
