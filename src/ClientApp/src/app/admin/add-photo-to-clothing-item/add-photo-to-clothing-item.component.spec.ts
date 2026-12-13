import { NO_ERRORS_SCHEMA } from '@angular/core';
import { testProviders } from '../../../testing/test-providers';
import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddPhotoToClothingItemComponent } from './add-photo-to-clothing-item.component';

describe('AddPhotoToClothingItemComponent', () => {
  let component: AddPhotoToClothingItemComponent;
  let fixture: ComponentFixture<AddPhotoToClothingItemComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [...testProviders],
      schemas: [NO_ERRORS_SCHEMA],
      declarations: [AddPhotoToClothingItemComponent]
    });
    fixture = TestBed.createComponent(AddPhotoToClothingItemComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
