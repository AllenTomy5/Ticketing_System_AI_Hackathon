export interface Epic {
  id: string;
  teamId: string;
  name: string;
  description: string | null;
  createdAt: string;
  ticketCount: number;
}
