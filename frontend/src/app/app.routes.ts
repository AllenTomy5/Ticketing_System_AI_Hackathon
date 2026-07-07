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
  { path: '', pathMatch: 'full', redirectTo: 'teams' },
  { path: '**', redirectTo: 'teams' },
];
