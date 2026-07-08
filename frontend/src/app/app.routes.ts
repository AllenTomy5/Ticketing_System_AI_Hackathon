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
    loadComponent: () =>
      import('./auth/verify-email/verify-email').then((m) => m.VerifyEmailComponent),
  },
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () => import('./layout/layout').then((m) => m.LayoutComponent),
    children: [
      {
        path: 'board',
        loadComponent: () => import('./board/board').then((m) => m.BoardComponent),
      },
      {
        path: 'teams',
        loadComponent: () =>
          import('./teams/teams-list/teams-list').then((m) => m.TeamsListComponent),
      },
      {
        path: 'epics',
        loadComponent: () =>
          import('./epics/epics-list/epics-list').then((m) => m.EpicsListComponent),
      },
      {
        path: 'tickets/new',
        loadComponent: () =>
          import('./tickets/ticket-form/ticket-form').then((m) => m.TicketFormComponent),
      },
      {
        path: 'tickets/:ticketId',
        loadComponent: () =>
          import('./tickets/ticket-form/ticket-form').then((m) => m.TicketFormComponent),
      },
      { path: '', pathMatch: 'full', redirectTo: 'board' },
    ],
  },
  {
    path: '**',
    loadComponent: () => import('./shared/not-found/not-found').then((m) => m.NotFoundComponent),
  },
];
