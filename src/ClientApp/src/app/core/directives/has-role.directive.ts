import {Directive, TemplateRef, ViewContainerRef, effect, inject, input} from '@angular/core';
import {AccountService} from '../../account/account.service';

/** Renders its template only for users who have one of the given roles, and reacts to sign-in/out. */
@Directive({selector: '[appHasRole]'})
export class HasRoleDirective {
  readonly appHasRole = input.required<string[]>();

  private readonly accountService = inject(AccountService);
  private readonly viewContainerRef = inject(ViewContainerRef);
  private readonly templateRef = inject(TemplateRef<unknown>);
  private hasView = false;

  constructor() {
    effect(() => {
      const roles = this.accountService.currentUser()?.roles ?? [];
      const allowed = roles.some(role => this.appHasRole().includes(role));

      if (allowed && !this.hasView) {
        this.viewContainerRef.createEmbeddedView(this.templateRef);
        this.hasView = true;
      } else if (!allowed && this.hasView) {
        this.viewContainerRef.clear();
        this.hasView = false;
      }
    });
  }
}