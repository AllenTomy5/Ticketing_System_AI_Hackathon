import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    title: 'Sign in · Ticket Tracker',
    loadComponent: () => import('./auth/login/login').then((m) => m.LoginComponent),
  },
  {
    path: 'register',
    title: 'Create account · Ticket Tracker',
    loadComponent: () => import('./auth/register/register').then((m) => m.RegisterComponent),
  },
  {
    path: 'verify-email',
    title: 'Verify email · Ticket Tracker',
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
        title: 'Board · Ticket Tracker',
        loadComponent: () => import('./board/board').then((m) => m.BoardComponent),
      },
      {
        path: 'teams',
        title: 'Teams · Ticket Tracker',
        loadComponent: () =>
          import('./teams/teams-list/teams-list').then((m) => m.TeamsListComponent),
      },
      {
        path: 'epics',
        title: 'Epics · Ticket Tracker',
        loadComponent: () =>
          import('./epics/epics-list/epics-list').then((m) => m.EpicsListComponent),
      },
      {
        path: 'tickets/new',
        title: 'New ticket · Ticket Tracker',
        loadComponent: () =>
          import('./tickets/ticket-form/ticket-form').then((m) => m.TicketFormComponent),
      },
      {
        path: 'tickets/:ticketId',
        title: 'Ticket · Ticket Tracker',
        loadComponent: () =>
          import('./tickets/ticket-form/ticket-form').then((m) => m.TicketFormComponent),
      },
      { path: '', pathMatch: 'full', redirectTo: 'board' },
    ],
  },
  {
    path: '**',
    title: 'Page not found · Ticket Tracker',
    loadComponent: () => import('./shared/not-found/not-found').then((m) => m.NotFoundComponent),
  },
];
