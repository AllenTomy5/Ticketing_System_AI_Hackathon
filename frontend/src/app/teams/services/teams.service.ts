import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Team } from '../models/team.model';

@Injectable({ providedIn: 'root' })
export class TeamsService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/api/teams`;

  getAll(): Observable<Team[]> {
    return this.http.get<Team[]>(this.base);
  }

  create(name: string): Observable<Team> {
    return this.http.post<Team>(this.base, { name });
  }

  update(id: string, name: string): Observable<Team> {
    return this.http.put<Team>(`${this.base}/${id}`, { name });
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
