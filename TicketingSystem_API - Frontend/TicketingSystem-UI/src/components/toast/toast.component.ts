import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { NotificationService } from '../../services/notification.service';
import { ToastMessage } from '../../models/ToastMessage';

@Component({
  selector: 'app-toast',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './toast.component.html',
  styleUrl: './toast.component.css'
})
export class ToastComponent implements OnInit{
 notifications: ToastMessage[] = [];

  constructor(private notificationService: NotificationService) {}

  ngOnInit(): void {
    this.notificationService.notifications.subscribe((notif) => {
      this.notifications.push(notif);
      // Remove after 3 seconds
      setTimeout(() => {
        this.notifications = this.notifications.filter(n => n !== notif);
      }, 3000);
    });
  }

  remove(notification: ToastMessage) {
    this.notifications = this.notifications.filter(n => n !== notification);
  }
}
