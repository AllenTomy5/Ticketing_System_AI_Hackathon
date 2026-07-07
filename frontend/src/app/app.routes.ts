import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () => import('./auth/login/login').then((m) => m.LoginComponent),
  },
  {
    path: 'register',
    loadComponent: () => import('./auth/register/register').then((m) => m.RegisterComponent),
  },
  {
    path: 'verify-email',
    loadComponent: () => import('./auth/verify-email/verify-email').then((m) => m.VerifyEmailComponent),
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
  {
    path: 'teams/:teamId/board',
    canActivate: [authGuard],
    loadComponent: () => import('./board/board').then((m) => m.BoardComponent),
  },
  {
    path: 'teams/:teamId/tickets',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./tickets/tickets-list/tickets-list').then((m) => m.TicketsListComponent),
  },
  {
    path: 'teams/:teamId/tickets/new',
    canActivate: [authGuard],
    loadComponent: () => import('./tickets/ticket-form/ticket-form').then((m) => m.TicketFormComponent),
  },
  {
    path: 'teams/:teamId/tickets/:ticketId',
    canActivate: [authGuard],
    loadComponent: () => import('./tickets/ticket-form/ticket-form').then((m) => m.TicketFormComponent),
  },
  { path: '', pathMatch: 'full', redirectTo: 'teams' },
  {
    path: '**',
    loadComponent: () => import('./shared/not-found/not-found').then((m) => m.NotFoundComponent),
  },
];
