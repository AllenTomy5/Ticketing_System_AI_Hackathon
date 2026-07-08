import { Injectable, signal } from '@angular/core';

const STORAGE_KEY = 'ts.selectedTeamId';

/**
 * Shared "currently selected team" used by the Board and Epics pages
 * (which pick a team via a dropdown, per the wireframes). Persisted to
 * localStorage so the selection survives navigation and reloads.
 */
@Injectable({ providedIn: 'root' })
export class TeamContextService {
  readonly selectedTeamId = signal<string | null>(this.readStored());

  setTeam(id: string | null): void {
    this.selectedTeamId.set(id);
    try {
      if (id) localStorage.setItem(STORAGE_KEY, id);
      else localStorage.removeItem(STORAGE_KEY);
    } catch {
      // localStorage unavailable — in-memory only
    }
  }

  private readStored(): string | null {
    try {
      return localStorage.getItem(STORAGE_KEY);
    } catch {
      return null;
    }
  }
}
