export type TicketType = 'Bug' | 'Task' | 'Story';
export type TicketState = 'Backlog' | 'Todo' | 'InProgress' | 'InReview' | 'Done';

export const TICKET_TYPES: readonly TicketType[] = ['Bug', 'Task', 'Story'];
export const TICKET_STATES: readonly TicketState[] = [
  'Backlog',
  'Todo',
  'InProgress',
  'InReview',
  'Done',
];

export interface Ticket {
  id: string;
  teamId: string;
  epicId: string | null;
  title: string;
  description: string | null;
  type: TicketType;
  state: TicketState;
  createdAt: string;
  modifiedAt: string;
}

export interface TicketPayload {
  teamId: string;
  epicId: string | null;
  title: string;
  description: string | null;
  type: TicketType;
  state: TicketState;
}
