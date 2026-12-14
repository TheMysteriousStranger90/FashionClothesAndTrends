import {ChangeDetectionStrategy, Component} from '@angular/core';
import {RouterLink, RouterLinkActive, RouterOutlet} from '@angular/router';
import {ADMIN_SECTIONS} from './admin-sections';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-admin-layout',
  templateUrl: './admin-layout.component.html',
  styleUrl: './admin-layout.component.sass',
  imports: [RouterOutlet, RouterLink, RouterLinkActive]
})
export class AdminLayoutComponent {
  protected readonly sections = ADMIN_SECTIONS;
}