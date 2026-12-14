import {ChangeDetectionStrategy, Component} from '@angular/core';
import {RouterLink} from '@angular/router';
import {ADMIN_SECTIONS} from '../admin-layout/admin-sections';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-admin-panel',
  templateUrl: './admin-panel.component.html',
  styleUrl: './admin-panel.component.sass',
  imports: [RouterLink]
})
export class AdminPanelComponent {
  protected readonly sections = ADMIN_SECTIONS;
}