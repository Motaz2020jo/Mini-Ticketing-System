import { Component, OnInit } from '@angular/core';
import { TicketDetails } from '../../models/ticket';
import { TicketService } from '../../services/ticket.service';
import { ActivatedRoute, Router } from '@angular/router';
import { DatePipe, NgIf } from '@angular/common';
import { NotificationService } from '../../services/notification.service';

@Component({
  selector: 'app-ticket-delete',
  standalone: true,
  imports: [NgIf,DatePipe],
  templateUrl: './ticket-delete.component.html',
  styleUrl: './ticket-delete.component.css'
})
export class TicketDeleteComponent implements OnInit{
  ticket!: TicketDetails;

  // Mapping values
  priorityMap: { [key: number]: string } = {
    0: 'Low',
    1: 'Medium',
    2: 'High',
  };

  statusMap: { [key: number]: string } = {
    0: 'Open',
    1: 'In Progress',
    2: 'Closed'
  };

  constructor(
    private ticketService: TicketService,
    private notificationService: NotificationService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.loadTicket(id);
  }

   getPriorityString(): string {
    return this.priorityMap[this.ticket.ticketPriority] || 'Unknown';
  }

  getStatusString(): string {
    return this.statusMap[this.ticket.ticketStatus] || 'Unknown';
  }
  
  loadTicket(id: number) {
    this.ticketService.GetTicketDetails(id).subscribe({
      next: (res) => this.ticket = res,
      error: (err) => {
        console.error('Failed to load ticket', err);
        this.notificationService.error('Failed to load ticket details');
        this.router.navigate(['/tickets']);
      }
    });
  }

  confirmDelete() {
    if (!this.ticket) return;

    this.ticketService.delete(this.ticket.ticketId).subscribe({
      next: (res) => {
        this.notificationService.success(res.message || 'Ticket deleted successfully!');
        this.router.navigate(['/tickets']);
      },
      error: (err) => {
        console.error('Delete failed', err);
        this.notificationService.error('Error occurred while creating ticket');
      }
    });
  }

  cancel() {
    this.router.navigate(['/tickets']);
  }
}
