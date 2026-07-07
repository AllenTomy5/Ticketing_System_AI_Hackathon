import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () => import('./auth/login/login').then((m) => m.LoginComponent),
  },
  {
    path: 'teams',
    canActivate: [authGuard],
    loadComponent: () => import('./teams/teams-list/teams-list').then((m) => m.TeamsListComponent),
  },
  {
    path: 'teams/:teamId/epics',
    canActivate: [authGuard],
    loadComponent: () => import('./epics/epics-list/epics-list').then((m) => m.EpicsListComponent),
  },
  { path: '', pathMatch: 'full', redirectTo: 'teams' },
  { path: '**', redirectTo: 'teams' },
];
