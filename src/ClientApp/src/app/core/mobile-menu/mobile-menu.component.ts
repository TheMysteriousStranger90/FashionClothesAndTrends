import {ChangeDetectionStrategy, Component, inject} from '@angular/core';
import {RouterLink, RouterLinkActive} from '@angular/router';
import {MatDialogClose, MatDialogRef} from '@angular/material/dialog';
import {MatButton, MatIconButton} from '@angular/material/button';
import {MatIcon} from '@angular/material/icon';
import {AccountService} from '../../account/account.service';
import {ThemeService} from '../services/theme.service';
import {ACCOUNT_LINKS, PRIMARY_LINKS} from '../navigation';

/** Small-screen navigation, opened from the header as a left-hand sheet. */
@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-mobile-menu',
  templateUrl: './mobile-menu.component.html',
  styleUrl: './mobile-menu.component.sass',
  imports: [RouterLink, RouterLinkActive, MatDialogClose, MatButton, MatIconButton, MatIcon]
})
export class MobileMenuComponent {
  private readonly dialogRef = inject(MatDialogRef<MobileMenuComponent>);
  protected readonly accountService = inject(AccountService);
  protected readonly theme = inject(ThemeService);
  protected readonly primaryLinks = PRIMARY_LINKS;
  protected readonly accountLinks = ACCOUNT_LINKS;

  signOut(): void {
    this.dialogRef.close();
    this.accountService.logout();
  }
}
