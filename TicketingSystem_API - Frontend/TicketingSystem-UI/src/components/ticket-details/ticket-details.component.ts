import { Component, OnInit } from '@angular/core';
import { TicketDetails } from '../../models/ticket';
import { PriorityEnum } from '../../models/priority-enum';
import { StatusEnum } from '../../models/status-enum';
import { TicketService } from '../../services/ticket.service';
import { ActivatedRoute } from '@angular/router';
import { DatePipe,NgIf } from '@angular/common';

@Component({
  selector: 'app-ticket-details',
  standalone: true,
  imports: [NgIf,DatePipe],
  templateUrl: './ticket-details.component.html',
  styleUrl: './ticket-details.component.css'
})
export class TicketDetailsComponent implements OnInit{
  fileBaseUrl = 'http://localhost:7038/Files/';
  ticket?: TicketDetails;
  TicketPriority = PriorityEnum;
  TicketStatus = StatusEnum;

  constructor(
    private ticketService: TicketService,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    const ticketId = Number(this.route.snapshot.paramMap.get('id'));
    if (ticketId) {
      this.ticketService.GetTicketDetails(ticketId)
        .subscribe(data => this.ticket = data);
    }
  } 
}
