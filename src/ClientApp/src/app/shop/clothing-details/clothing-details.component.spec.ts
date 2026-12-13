import { NO_ERRORS_SCHEMA } from '@angular/core';
import { testProviders } from '../../../testing/test-providers';
import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ClothingDetailsComponent } from './clothing-details.component';

describe('ClothingDetailsComponent', () => {
  let component: ClothingDetailsComponent;
  let fixture: ComponentFixture<ClothingDetailsComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [...testProviders],
      schemas: [NO_ERRORS_SCHEMA],
      declarations: [ClothingDetailsComponent]
    });
    fixture = TestBed.createComponent(ClothingDetailsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
