import { Component, ChangeDetectionStrategy, ChangeDetectorRef, OnInit, inject } from '@angular/core';
import { AccountService } from '../../account/account.service';
import { BasketService } from '../../basket/basket.service';
import { NotificationsService } from '../../notifications/notifications.service';
import { BasketItem } from '../../shared/models/basket';
import { Notification } from '../../shared/models/notification';
import { MatToolbar } from '@angular/material/toolbar';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { MatButton } from '@angular/material/button';
import { MatIcon } from '@angular/material/icon';
import { AsyncPipe } from '@angular/common';
import { MatMenuTrigger, MatMenu, MatMenuItem } from '@angular/material/menu';
import { HasRoleDirective } from '../directives/has-role.directive';
import { MatDivider } from '@angular/material/divider';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-nav-bar',
    templateUrl: './nav-bar.component.html',
    styleUrls: ['./nav-bar.component.sass'],
    imports: [MatToolbar, RouterLink, MatButton, RouterLinkActive, MatIcon, MatMenuTrigger, MatMenu, HasRoleDirective, MatMenuItem, MatDivider, AsyncPipe]
})
export class NavBarComponent implements OnInit {
  basketService = inject(BasketService);
  accountService = inject(AccountService);
  private notificationsService = inject(NotificationsService);
  private cdr = inject(ChangeDetectorRef);


  unreadNotificationsCount: number = 0;

  ngOnInit(): void {
    this.accountService.currentUser$.subscribe(user => {
      if (user) this.loadUnreadNotificationsCount();
      else {
        this.unreadNotificationsCount = 0;
        this.cdr.markForCheck();
      }
    });
  }

  getCount(items: BasketItem[]) {
    return items.reduce((sum, item) => sum + item.quantity, 0);
  }

  loadUnreadNotificationsCount(): void {
    this.notificationsService.getUnreadNotificationsByUserId().subscribe({
      next: (notifications: Notification[]) => {
        this.unreadNotificationsCount = notifications.length;
        this.cdr.markForCheck();
      },
      error: error => console.error('Error fetching unread notifications', error)
    });
  }
}
