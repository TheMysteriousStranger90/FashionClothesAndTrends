import {Component, WritableSignal, signal} from '@angular/core';
import {TestBed} from '@angular/core/testing';
import {testProviders} from '../../../testing/test-providers';
import {AccountService} from '../../account/account.service';
import {User} from '../../shared/models/user';
import {HasRoleDirective} from './has-role.directive';

@Component({
  imports: [HasRoleDirective],
  template: `<p *appHasRole="['Administrator']">admin panel</p>`
})
class HostComponent {
}

function render(currentUser: WritableSignal<Partial<User> | null>) {
  TestBed.configureTestingModule({
    providers: [...testProviders, {provide: AccountService, useValue: {currentUser}}]
  });
  const fixture = TestBed.createComponent(HostComponent);
  fixture.detectChanges();
  return {
    text: () => (fixture.nativeElement as HTMLElement).textContent ?? '',
    refresh: () => fixture.detectChanges()
  };
}

describe('HasRoleDirective', () => {
  it('shows the content to a user with the role', () => {
    expect(render(signal({roles: ['Buyer', 'Administrator']})).text()).toContain('admin panel');
  });

  it('hides the content from a user without the role', () => {
    expect(render(signal({roles: ['Buyer']})).text()).not.toContain('admin panel');
  });

  it('hides the content from an anonymous visitor without throwing', () => {
    expect(render(signal(null)).text()).not.toContain('admin panel');
  });

  it('follows sign-in and sign-out', () => {
    const user = signal<Partial<User> | null>(null);
    const view = render(user);

    user.set({roles: ['Administrator']});
    view.refresh();
    expect(view.text()).toContain('admin panel');

    user.set(null);
    view.refresh();
    expect(view.text()).not.toContain('admin panel');
  });
});