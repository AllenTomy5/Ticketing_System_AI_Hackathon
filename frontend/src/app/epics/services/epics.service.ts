import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Epic } from '../models/epic.model';

@Injectable({ providedIn: 'root' })
export class EpicsService {
  private readonly http = inject(HttpClient);

  private base(teamId: string): string {
    return `${environment.apiBaseUrl}/api/teams/${teamId}/epics`;
  }

  getAll(teamId: string): Observable<Epic[]> {
    return this.http.get<Epic[]>(this.base(teamId));
  }

  create(teamId: string, name: string, description: string | null): Observable<Epic> {
    return this.http.post<Epic>(this.base(teamId), { name, description });
  }

  update(teamId: string, id: string, name: string, description: string | null): Observable<Epic> {
    return this.http.put<Epic>(`${this.base(teamId)}/${id}`, { name, description });
  }

  delete(teamId: string, id: string): Observable<void> {
    return this.http.delete<void>(`${this.base(teamId)}/${id}`);
  }
}
