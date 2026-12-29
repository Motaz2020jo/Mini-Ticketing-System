import { PriorityEnum } from "./priority-enum";
import { StatusEnum } from "./status-enum";

export interface Login {
  username: string;
  password: string;
}

export interface DisplayTicket {
  ticketId: number;
  title: string;
  ticketPriority: PriorityEnum;
  ticketStatus: StatusEnum;
  createdDate: string;
  createdBy: string;
  attachmentPath?: string;
}

export interface CreateTicket {
  title: string;
  description: string;
}

export interface EditTicket {
  ticketId: number;
  title: string;
  description: string;
  ticketPriority: PriorityEnum;
  ticketStatus: StatusEnum;
}

export interface TicketDetails {
  ticketId: number;
  title: string;
  description: string;
  ticketPriority: PriorityEnum;
  ticketStatus: StatusEnum;
  createdBy: string;
  createdDate: string;
  attachmentPath?: string;
}

export interface TicketStats {
  TotalOpenTickets: number;
  TotalInprogressTickets: number;
  TotalCloseTickets: number;
}