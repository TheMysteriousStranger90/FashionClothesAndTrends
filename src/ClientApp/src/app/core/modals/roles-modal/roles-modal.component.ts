import { Component, OnInit, ChangeDetectionStrategy, inject } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogContent, MatDialogTitle, MatDialogActions } from '@angular/material/dialog';
import { CdkScrollable } from '@angular/cdk/scrolling';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';

import { MatCheckbox } from '@angular/material/checkbox';
import { MatButton } from '@angular/material/button';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-roles-modal',
    templateUrl: './roles-modal.component.html',
    styleUrls: ['./roles-modal.component.sass'],
    imports: [CdkScrollable, MatDialogContent, MatDialogTitle, ReactiveFormsModule, FormsModule, MatCheckbox, MatDialogActions, MatButton]
})

export class RolesModalComponent implements OnInit {
  dialogRef = inject<MatDialogRef<RolesModalComponent>>(MatDialogRef);
  data = inject(MAT_DIALOG_DATA);

  username = '';
  availableRoles: any[] = [];
  selectedRoles: any[] = [];
  roleSelections: { [role: string]: boolean } = {};

  ngOnInit(): void {
    this.username = this.data.username;
    this.availableRoles = this.data.availableRoles;
    this.selectedRoles = this.data.selectedRoles;

    for (let role of this.availableRoles) {
      this.roleSelections[role] = this.selectedRoles.includes(role);
    }
  }

  updateChecked(role: string) {
    if (this.roleSelections[role]) {
      if (!this.selectedRoles.includes(role)) {
        this.selectedRoles.push(role);
      }
    } else {
      const index = this.selectedRoles.indexOf(role);
      if (index !== -1) {
        this.selectedRoles.splice(index, 1);
      }
    }
  }

  onNoClick(): void {
    this.dialogRef.close();
  }
}
