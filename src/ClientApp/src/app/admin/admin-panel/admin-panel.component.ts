import {ChangeDetectionStrategy, Component, inject} from '@angular/core';
import {RouterLink} from '@angular/router';
import {ADMIN_SECTIONS} from '../admin-layout/admin-sections';
import {AdminService} from '../admin.service';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-admin-panel',
  templateUrl: './admin-panel.component.html',
  styleUrl: './admin-panel.component.sass',
  imports: [RouterLink]
})
export class AdminPanelComponent {
  private readonly adminService = inject(AdminService);

  protected readonly sections = ADMIN_SECTIONS;

  protected openJobsDashboard(): void {
    // A failure is already shown as a toast by the error interceptor.
    this.adminService.openJobsDashboard().subscribe({error: () => undefined});
  }
}
