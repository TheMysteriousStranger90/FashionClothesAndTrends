import { NO_ERRORS_SCHEMA } from '@angular/core';
import { testProviders } from '../../../testing/test-providers';
import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ClothingItemComponent } from './clothing-item.component';

describe('ClothingItemComponent', () => {
  let component: ClothingItemComponent;
  let fixture: ComponentFixture<ClothingItemComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [...testProviders],
      schemas: [NO_ERRORS_SCHEMA],
      declarations: [ClothingItemComponent]
    });
    fixture = TestBed.createComponent(ClothingItemComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
