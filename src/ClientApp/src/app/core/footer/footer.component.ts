import {ChangeDetectionStrategy, Component, inject} from '@angular/core';
import {RouterLink} from '@angular/router';
import {AccountService} from '../../account/account.service';
import {ACCOUNT_LINKS} from '../navigation';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-footer',
  templateUrl: './footer.component.html',
  styleUrl: './footer.component.sass',
  imports: [RouterLink]
})
export class FooterComponent {
  protected readonly accountService = inject(AccountService);
  protected readonly accountLinks = ACCOUNT_LINKS;
  protected readonly year = new Date().getFullYear();
}
