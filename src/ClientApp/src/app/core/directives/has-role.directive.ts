import {Directive, Input, OnInit, TemplateRef, ViewContainerRef} from '@angular/core';
import {take} from 'rxjs';
import {AccountService} from '../../account/account.service';
import {User} from '../../shared/models/user';

@Directive({
  standalone: false,
  selector: '[appHasRole]'
})
export class HasRoleDirective implements OnInit {
  @Input() appHasRole: string[] = [];
  user: User = {} as User;

  constructor(private viewContainerRef: ViewContainerRef, private templateRef: TemplateRef<any>,
              private accountService: AccountService) {
    this.accountService.currentUser$.pipe(take(1)).subscribe({
      next: user => {
        if (user) this.user = user
      }
    })
  }

  ngOnInit(): void {
    // Anonymous visitors have no roles; treat that as "not allowed" instead of crashing.
    if (this.user.roles?.some(r => this.appHasRole.includes(r))) {
      this.viewContainerRef.createEmbeddedView(this.templateRef);
    } else {
      this.viewContainerRef.clear()
    }
  }
}
