import {ChangeDetectionStrategy, Component, OnInit, inject} from '@angular/core';
import {RouterOutlet} from '@angular/router';
import {MatProgressBar} from '@angular/material/progress-bar';
import {AccountService} from './account/account.service';
import {BasketService} from './basket/basket.service';
import {HeaderComponent} from './core/header/header.component';
import {FooterComponent} from './core/footer/footer.component';
import {BusyService} from './core/services/busy.service';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.sass'],
  imports: [RouterOutlet, HeaderComponent, FooterComponent, MatProgressBar]
})
export class AppComponent implements OnInit {
  private readonly accountService = inject(AccountService);
  private readonly basketService = inject(BasketService);
  protected readonly busy = inject(BusyService);

  ngOnInit(): void {
    // The user itself is restored synchronously by AccountService; only side effects start here.
    this.accountService.connectRealtime();
    this.basketService.loadFromStorage();
  }
}