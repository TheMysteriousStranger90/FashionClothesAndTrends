import {ChangeDetectionStrategy, Component, inject} from '@angular/core';
import {RouterLink, RouterLinkActive, RouterOutlet} from '@angular/router';
import {ADMIN_SECTIONS} from './admin-sections';
import {AdminService} from '../admin.service';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-admin-layout',
  templateUrl: './admin-layout.component.html',
  styleUrl: './admin-layout.component.sass',
  imports: [RouterOutlet, RouterLink, RouterLinkActive]
})
export class AdminLayoutComponent {
  private readonly adminService = inject(AdminService);

  protected readonly sections = ADMIN_SECTIONS;

  protected openJobsDashboard(): void {
    // A failure is already shown as a toast by the error interceptor.
    this.adminService.openJobsDashboard().subscribe({error: () => undefined});
  }
}
