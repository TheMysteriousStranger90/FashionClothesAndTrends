import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { BehaviorSubject } from 'rxjs';
import { testProviders } from '../../../testing/test-providers';
import { AccountService } from '../../account/account.service';
import { User } from '../../shared/models/user';
import { HasRoleDirective } from './has-role.directive';

@Component({
  standalone: false,
  template: `<p *appHasRole="['Administrator']">admin panel</p>`
})
class HostComponent {
}

function render(user: Partial<User> | null): string {
  TestBed.configureTestingModule({
    declarations: [HasRoleDirective, HostComponent],
    providers: [
      ...testProviders,
      { provide: AccountService, useValue: { currentUser$: new BehaviorSubject(user) } }
    ]
  });
  const fixture = TestBed.createComponent(HostComponent);
  fixture.detectChanges();
  return (fixture.nativeElement as HTMLElement).textContent ?? '';
}

describe('HasRoleDirective', () => {
  it('shows the content to a user with the role', () => {
    expect(render({ roles: ['Buyer', 'Administrator'] })).toContain('admin panel');
  });

  it('hides the content from a user without the role', () => {
    expect(render({ roles: ['Buyer'] })).not.toContain('admin panel');
  });

  it('hides the content from an anonymous visitor without throwing', () => {
    expect(render(null)).not.toContain('admin panel');
  });
});