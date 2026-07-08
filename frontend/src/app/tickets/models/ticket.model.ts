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

/**
 * Display labels for states (wireframe naming). The wire values stay the
 * backend enum names; only the UI text changes.
 */
export const STATE_LABELS: Record<TicketState, string> = {
  Backlog: 'New',
  Todo: 'Ready for Implementation',
  InProgress: 'In Progress',
  InReview: 'Ready for Acceptance',
  Done: 'Done',
};

export function stateLabel(state: TicketState): string {
  return STATE_LABELS[state] ?? state;
}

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
