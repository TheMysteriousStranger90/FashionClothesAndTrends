import {ChangeDetectionStrategy, Component, OnInit, inject} from '@angular/core';
import {RouterOutlet} from '@angular/router';
import {NgxSpinnerModule} from 'ngx-spinner';
import {AccountService} from './account/account.service';
import {BasketService} from './basket/basket.service';
import {NavBarComponent} from './core/nav-bar/nav-bar.component';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.sass'],
  imports: [RouterOutlet, NavBarComponent, NgxSpinnerModule]
})
export class AppComponent implements OnInit {
  private readonly accountService = inject(AccountService);
  private readonly basketService = inject(BasketService);

  ngOnInit(): void {
    // The user itself is restored synchronously by AccountService; only side effects start here.
    this.accountService.connectRealtime();
    this.basketService.loadFromStorage();
  }
}