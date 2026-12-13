import { NO_ERRORS_SCHEMA } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { FormsModule } from '@angular/forms';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MAT_DIALOG_DATA } from '@angular/material/dialog';
import { testProviders } from '../../../../testing/test-providers';
import { RolesModalComponent } from './roles-modal.component';

describe('RolesModalComponent', () => {
  function create(selectedRoles: string[]) {
    TestBed.configureTestingModule({
      imports: [FormsModule, MatCheckboxModule],
      declarations: [RolesModalComponent],
      schemas: [NO_ERRORS_SCHEMA],
      providers: [
        ...testProviders,
        {
          provide: MAT_DIALOG_DATA,
          useValue: { username: 'bob', availableRoles: ['Administrator', 'Buyer'], selectedRoles }
        }
      ]
    });
    const fixture = TestBed.createComponent(RolesModalComponent);
    fixture.detectChanges();
    return fixture.componentInstance;
  }

  it('ticks the roles the user already has', () => {
    const component = create(['Buyer']);

    expect(component.username).toBe('bob');
    expect(component.roleSelections).toEqual({ Administrator: false, Buyer: true });
  });

  it('adds and removes roles as they are toggled', () => {
    const component = create(['Buyer']);

    component.roleSelections['Administrator'] = true;
    component.updateChecked('Administrator');
    component.roleSelections['Buyer'] = false;
    component.updateChecked('Buyer');

    expect(component.selectedRoles).toEqual(['Administrator']);
  });
});
