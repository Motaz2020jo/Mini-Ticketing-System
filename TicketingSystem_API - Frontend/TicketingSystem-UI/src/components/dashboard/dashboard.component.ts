import { Component, OnInit } from '@angular/core';
import { TicketService } from '../../services/ticket.service';
import { TicketStats } from '../../models/ticket';
import { HttpHeaders } from '@angular/common/http';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
  stats: TicketStats = {TotalOpenTickets: 0, TotalInprogressTickets: 0, TotalCloseTickets:0};

  constructor(private ticketService: TicketService) { }

  ngOnInit(): void {
    this.loadStats();
  }

  loadStats() {
    const token = localStorage.getItem('token');
    const headers = new HttpHeaders ({
      'Authorization': `Bearer ${token}`
    });
    this.ticketService.getStats().subscribe({
      next: (res) => this.stats = res,
      error: (err) => console.error(err)
    });
  }
}