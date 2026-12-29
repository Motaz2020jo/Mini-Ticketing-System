import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { TicketService } from '../../services/ticket.service';
import { DisplayTicket } from '../../models/ticket';
import { PriorityEnum } from '../../models/priority-enum';
import { StatusEnum } from '../../models/status-enum';
import { AuthenticationService } from '../../services/authentication.service';
import { HttpHeaders } from '@angular/common/http';

@Component({
  selector: 'app-ticket-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,   
    RouterModule,
    ReactiveFormsModule
  ],
  templateUrl: './ticket-list.component.html'
})
export class TicketListComponent implements OnInit{

  role:string|null =  "";
  tickets: DisplayTicket[] = [];
  TicketPriority = PriorityEnum;
  TicketStatus = StatusEnum;

  // Search
  searchTitle: string = '';
  searchStatus?: number;
  searchPriority?: number;

  // Pagination
  pageNumber: number = 1;
  pageSize: number = 10;
  totalPages: number = 1;
  pages: number[] = [];  

  constructor(private ticketService: TicketService, private authService:AuthenticationService) { }

  ngOnInit(): void {
    this.role = this.authService.getRole();
    this.loadTickets();
  }

  loadTickets(): void {
    if (this.searchTitle || this.searchStatus != null || this.searchPriority != null) {
      this.ticketService.searchPaged(
        this.searchTitle,
        this.searchStatus,
        this.searchPriority,
        this.pageNumber,
        this.pageSize,
        this.role || 'User'
      ).subscribe({
        next: (data) => {
          this.tickets = data.items;
          this.totalPages = Math.ceil(data.totalCount / this.pageSize);
          this.pages = Array.from({ length: this.totalPages }, (_, i) => i + 1);
        },
        error: (err) => console.error(err)
      });
    } else {
      this.ticketService.getPaged(this.pageNumber, this.pageSize)
        .subscribe({
          next: (data) => {
            this.tickets = data.items;
            this.totalPages = Math.ceil(data.totalCount / this.pageSize);
            this.pages = Array.from({ length: this.totalPages }, (_, i) => i + 1);
          },
          error: (err) => console.error(err)
        });
    }
  }

  search(): void {
    this.pageNumber = 1;    
    this.loadTickets();
  }

  // deleteTicket(id: number): void {
  //   if (confirm('Are you sure you want to delete this ticket?')) {
  //     this.ticketService.delete(id)
  //       .subscribe(() => this.loadTickets());
  //   }
  // }

  pageChanged(newPage: number): void {
    if(newPage < 1 || newPage > this.totalPages) return;
    this.pageNumber = newPage;
    this.loadTickets();
  }

  resetFilters() {
    this.searchTitle = '';
    this.searchStatus = undefined;
    this.searchPriority = undefined;
    this.search();
  }
}