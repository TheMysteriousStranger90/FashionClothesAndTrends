import {TestBed} from '@angular/core/testing';
import {testProviders} from '../../../testing/test-providers';
import {NotFoundComponent} from './not-found.component';

describe('NotFoundComponent', () => {
  it('explains the problem and points back to the shop', () => {
    TestBed.configureTestingModule({imports: [NotFoundComponent], providers: [...testProviders]});
    const fixture = TestBed.createComponent(NotFoundComponent);
    fixture.detectChanges();
    const element = fixture.nativeElement as HTMLElement;

    expect(element.querySelector('h1')?.textContent).toContain("This page isn't here");
    expect(element.querySelector('a[href=\"/shop\"]')?.textContent).toContain('Browse the shop');
  });
});