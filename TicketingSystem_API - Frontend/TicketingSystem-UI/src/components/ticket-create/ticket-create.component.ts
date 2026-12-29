import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { TicketService } from '../../services/ticket.service';
import { Router } from '@angular/router';
import { NotificationService } from '../../services/notification.service';


@Component({
  selector: 'app-ticket-create',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './ticket-create.component.html'
})
export class TicketCreateComponent {
  ticketForm: FormGroup;
  selectedFile: File | null = null;

  constructor(
    private fb: FormBuilder,
    private ticketService: TicketService,
    private notificationService: NotificationService,
    private router: Router
  ) {
    
    this.ticketForm = this.fb.group({
      title: ['', [Validators.required, Validators.maxLength(100)]],
      description: ['', [Validators.required, Validators.maxLength(1000)]],
    });
  }

  
  onFileSelected(event: any) {
    const file = event.target.files[0];
    if (file) {
      this.selectedFile = file;
    }
  }

  onSubmit() {
    if (this.ticketForm.valid) {
      
      this.ticketService.create(this.ticketForm.value, this.selectedFile || undefined)
        .subscribe({
          next: (res) => {
            this.notificationService.success(res.message || 'Ticket Created Successfully!');
            this.router.navigate(['/tickets']);
          },
          error: (err) => {
            console.error(err);
            this.notificationService.error('Error occurred while creating ticket');
          }
        });
    }
  }
}