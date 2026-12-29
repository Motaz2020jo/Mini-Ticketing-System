import { Component, OnInit } from '@angular/core';
import { TicketService } from '../../services/ticket.service';
import { Router } from '@angular/router';
import { ActivatedRoute } from '@angular/router';
import { EditTicket } from '../../models/ticket';
import { FormsModule } from '@angular/forms';
import { NgFor, NgIf } from '@angular/common';
import { PriorityEnum } from '../../models/priority-enum';
import { StatusEnum } from '../../models/status-enum';
import { NotificationService } from '../../services/notification.service';


@Component({
  selector: 'app-ticket-edit',
  standalone: true,
  imports: [FormsModule,NgIf,NgFor],
  templateUrl: './ticket-edit.component.html',
  styleUrl: './ticket-edit.component.css'
})
export class TicketEditComponent implements OnInit{
  ticket!: EditTicket;
  priorityOptions = Object.keys(PriorityEnum)
    .filter(k => isNaN(Number(k)))
    .map(key => ({ label: key, value: PriorityEnum[key as keyof typeof PriorityEnum] }));

  statusOptions = Object.keys(StatusEnum)
    .filter(k => isNaN(Number(k)))
    .map(key => ({ label: key, value: StatusEnum[key as keyof typeof StatusEnum] }));
    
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

  loadTicket(id: number) {
    this.ticketService.GetTicketById(id).subscribe(res => {
      this.ticket = res;
    });
  }

  onSubmit() {
    console.log('Ticket Data:', this.ticket);
    this.ticketService.update(this.ticket).subscribe({
      next: (res) => {
        this.notificationService.success(res.message || 'Ticket updated successfully');
        this.router.navigate(['/tickets']);
      },
      error: (err) => {
        console.error('Update failed', err);
        this.notificationService.error('Error occurred while creating ticket');
      }
    });
  }
}
