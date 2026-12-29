import { Injectable } from '@angular/core';
import { Observable, Subject } from 'rxjs';
import { ToastMessage } from '../models/ToastMessage';

@Injectable({
  providedIn: 'root'
})
export class NotificationService {
  private subject = new Subject<ToastMessage>();
  
  constructor() { }

  get notifications(): Observable<ToastMessage> {
    return this.subject.asObservable();
  }

  success(message: string) {
    this.subject.next({ type: 'success', message });
  }

  error(message: string) {
    this.subject.next({ type: 'error', message });
  }
}
