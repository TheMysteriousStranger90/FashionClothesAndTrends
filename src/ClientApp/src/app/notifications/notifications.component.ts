import { Component, OnInit, ChangeDetectionStrategy, inject, signal } from '@angular/core';
import { NotificationsService } from './notifications.service';
import { Notification } from '../shared/models/notification';

import { MatButton } from '@angular/material/button';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-notifications',
    templateUrl: './notifications.component.html',
    styleUrls: ['./notifications.component.sass'],
    imports: [MatButton]
})
export class NotificationsComponent implements OnInit {
  private notificationsService = inject(NotificationsService);

  readonly unreadNotifications = signal<Notification[]>([]);

  ngOnInit(): void {
    this.loadUnreadNotifications();
  }

  loadUnreadNotifications(): void {
    this.notificationsService.getUnreadNotificationsByUserId().subscribe({
      next: notifications => this.unreadNotifications.set(notifications)
    });
  }

  markAsRead(notificationId: string): void {
    this.notificationsService.markNotificationAsRead(notificationId).subscribe({
      next: () => this.unreadNotifications.update(list => list.filter(n => n.id !== notificationId))
    });
  }
}
