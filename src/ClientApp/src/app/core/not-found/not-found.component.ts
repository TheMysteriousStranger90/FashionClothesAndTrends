import {ChangeDetectionStrategy, Component} from '@angular/core';
import {RouterLink} from '@angular/router';
import {MatButton} from '@angular/material/button';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-not-found',
  styleUrl: './not-found.component.sass',
  imports: [RouterLink, MatButton],
  template: `
    <section class="page not-found">
      <p class="not-found__code">404</p>
      <h1 class="page-title">This page isn't here</h1>
      <p class="page-lede">The link may be old or mistyped. Everything in the collection is still in the shop.</p>
      <div class="not-found__actions">
        <a mat-flat-button routerLink="/shop">Browse the shop</a>
        <a mat-button routerLink="/home">Go to the home page</a>
      </div>
    </section>
  `
})
export class NotFoundComponent {
}