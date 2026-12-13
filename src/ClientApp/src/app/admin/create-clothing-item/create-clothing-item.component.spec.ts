import { NO_ERRORS_SCHEMA } from '@angular/core';
import { testProviders } from '../../../testing/test-providers';
import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateClothingItemComponent } from './create-clothing-item.component';

describe('CreateClothingItemComponent', () => {
  let component: CreateClothingItemComponent;
  let fixture: ComponentFixture<CreateClothingItemComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [...testProviders],
      schemas: [NO_ERRORS_SCHEMA],
      declarations: [CreateClothingItemComponent]
    });
    fixture = TestBed.createComponent(CreateClothingItemComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
