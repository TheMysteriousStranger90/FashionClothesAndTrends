import { Component, OnInit, ChangeDetectionStrategy, inject, signal } from '@angular/core';
import {MatDialog, MatDialogRef} from '@angular/material/dialog';
import {RolesModalComponent} from '../../core/modals/roles-modal/roles-modal.component';
import {User} from '../../shared/models/user';
import {AdminService} from '../admin.service';
import { MatCard, MatCardContent } from '@angular/material/card';


@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-user-management',
    templateUrl: './user-management.component.html',
    styleUrls: ['./user-management.component.sass'],
    imports: [MatCard, MatCardContent]
})
export class UserManagementComponent implements OnInit {
  private adminService = inject(AdminService);
  private dialog = inject(MatDialog);

  readonly users = signal<User[]>([]);
  dialogRef: MatDialogRef<RolesModalComponent> | undefined;
  availableRoles = [
    'Administrator',
    'Buyer',
  ];

  ngOnInit(): void {
    this.getUsersWithRoles();
  }

  getUsersWithRoles() {
    this.adminService.getUsersWithRoles().subscribe({
      next: users => this.users.set(users)
    });
  }

  addRole(roleName: string): void {
    this.adminService.addRole(roleName).subscribe();
  }

  deleteRole(roleName: string): void {
    this.adminService.deleteRole(roleName).subscribe();
  }

  openRolesModal(user: User) {
    this.dialogRef = this.dialog.open(RolesModalComponent, {
      data: {
        username: user.username,
        availableRoles: this.availableRoles,
        selectedRoles: [...user.roles]
      }
    });

    this.dialogRef.afterClosed().subscribe(selectedRoles => {
      if (selectedRoles && !this.arrayEqual(selectedRoles, user.roles)) {
        this.adminService.updateUserRoles(user.username, selectedRoles).subscribe({
          next: roles => this.users.update(list => list.map(u => u.username === user.username ? {...u, roles} : u))
        });
      }
    });
  }

  private arrayEqual(arr1: string[], arr2: string[]) {
    return JSON.stringify([...arr1].sort()) === JSON.stringify([...arr2].sort());
  }
}
