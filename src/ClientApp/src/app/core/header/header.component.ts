import {ChangeDetectionStrategy, Component, computed, inject} from '@angular/core';
import {toObservable, toSignal} from '@angular/core/rxjs-interop';
import {RouterLink, RouterLinkActive} from '@angular/router';
import {MatButton, MatIconButton} from '@angular/material/button';
import {MatIcon} from '@angular/material/icon';
import {MatMenu, MatMenuItem, MatMenuTrigger} from '@angular/material/menu';
import {MatDivider} from '@angular/material/divider';
import {MatDialog} from '@angular/material/dialog';
import {catchError, map, of, switchMap} from 'rxjs';
import {AccountService} from '../../account/account.service';
import {BasketService} from '../../basket/basket.service';
import {NotificationsService} from '../../notifications/notifications.service';
import {ThemeService} from '../services/theme.service';
import {MobileMenuComponent} from '../mobile-menu/mobile-menu.component';
import {ACCOUNT_LINKS, PRIMARY_LINKS} from '../navigation';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrl: './header.component.sass',
  imports: [RouterLink, RouterLinkActive, MatButton, MatIconButton, MatIcon, MatMenu, MatMenuItem, MatMenuTrigger,
    MatDivider]
})
export class HeaderComponent {
  private readonly dialog = inject(MatDialog);
  private readonly notificationsService = inject(NotificationsService);
  protected readonly accountService = inject(AccountService);
  protected readonly basketService = inject(BasketService);
  protected readonly theme = inject(ThemeService);

  protected readonly primaryLinks = PRIMARY_LINKS;
  protected readonly accountLinks = ACCOUNT_LINKS;
  protected readonly user = this.accountService.currentUser;
  protected readonly initials = computed(() => {
    const user = this.user();
    return user ? `${user.firstName.charAt(0)}${user.lastName.charAt(0)}`.toUpperCase() : '';
  });

  /** Unread notifications for the signed-in user; refetched whenever the user changes. */
  protected readonly unreadCount = toSignal(
    toObservable(this.accountService.currentUser).pipe(
      switchMap(user => user
        ? this.notificationsService.getUnreadNotificationsByUserId().pipe(
          map(list => list.length),
          catchError(() => of(0)))
        : of(0))
    ),
    {initialValue: 0}
  );

  openMobileMenu(): void {
    this.dialog.open(MobileMenuComponent, {
      panelClass: 'mobile-menu-panel',
      position: {left: '0', top: '0'},
      height: '100dvh',
      width: 'min(88vw, 360px)',
      maxWidth: '100vw',
      autoFocus: 'first-tabbable',
      ariaLabel: 'Menu'
    });
  }
}
