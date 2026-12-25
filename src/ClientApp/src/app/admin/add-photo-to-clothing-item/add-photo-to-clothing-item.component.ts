import { Component, OnInit, ChangeDetectionStrategy, ChangeDetectorRef, inject } from '@angular/core';
import { FileUploader, FileDropDirective, FileSelectDirective } from 'ng2-file-upload';
import { take } from 'rxjs';
import { AccountService } from '../../account/account.service';
import { PhotosService } from '../../core/services/photos.service';
import { ClothingItem } from '../../shared/models/clothing-item';
import { ClothingPhoto } from '../../shared/models/clothing-photo';
import { User } from '../../shared/models/user';
import { ShopService } from '../../shop/shop.service';
import { environment } from '../../../environments/environment';
import { DecimalPipe } from '@angular/common';
import { MatIcon } from '@angular/material/icon';
import { MatButton } from '@angular/material/button';
import { MatProgressBar } from '@angular/material/progress-bar';
import {ToastService} from '../../core/services/toast.service';
import {showUploadErrors} from '../../shared/upload-errors';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-add-photo-to-clothing-item',
    templateUrl: './add-photo-to-clothing-item.component.html',
    styleUrls: ['./add-photo-to-clothing-item.component.sass'],
    imports: [MatIcon, MatButton, FileDropDirective, FileSelectDirective, MatProgressBar, DecimalPipe]
})
export class AddPhotoToClothingItemComponent implements OnInit {
  private shopService = inject(ShopService);
  private photosService = inject(PhotosService);
  private accountService = inject(AccountService);
  private toast = inject(ToastService);
  private cdr = inject(ChangeDetectorRef);

  clothingItems: ClothingItem[] = [];
  selectedClothingItem: ClothingItem | null = null;
  uploader: FileUploader;
  hasBaseDropZoneOver = false;
  baseUrl = environment.apiUrl;
  user: User | undefined;

  constructor() {
    const user = this.accountService.currentUser();
    if (user) this.user = user;

    this.uploader = new FileUploader({
      url: this.baseUrl + 'photos/clothing-item/' + (this.selectedClothingItem?.id ?? ''),
      authToken: 'Bearer ' + this.user?.token,
      isHTML5: true,
      allowedFileType: ['image'],
      removeAfterUpload: true,
      autoUpload: false,
      maxFileSize: 10 * 1024 * 1024
    });

    showUploadErrors(this.uploader, this.toast);

    this.uploader.onAfterAddingFile = (file) => {
      file.withCredentials = false;
      this.cdr.markForCheck();
    };
    this.uploader.onProgressAll = () => this.cdr.markForCheck();
    this.uploader.onCompleteAll = () => this.cdr.markForCheck();

    this.uploader.onSuccessItem = (item, response, status, headers) => {
      if (response) {
        const photo = JSON.parse(response);
        if (this.selectedClothingItem) {
          this.selectedClothingItem.pictureUrl = photo.url;
          this.selectedClothingItem.clothingItemPhotos.push(photo);
        }
        this.cdr.markForCheck();
      }
    };
  }

  ngOnInit(): void {
    this.loadClothingItems();
  }

  loadClothingItems(): void {
    this.shopService.getAllClothingItems().subscribe({
      next: (items) => {
        this.clothingItems = items;
        this.cdr.markForCheck();
      },
      error: (error) => console.error('Error loading clothing items', error)
    });
  }

  selectClothingItem(item: ClothingItem): void {
    this.selectedClothingItem = item;
    this.uploader.setOptions({ url: `${this.baseUrl}photos/clothing-item/${item.id}` });
  }

  fileOverBase(isOver: boolean): void {
    this.hasBaseDropZoneOver = isOver;
    this.cdr.markForCheck();
  }

  setMainPhoto(photo: ClothingPhoto): void {
    if (!this.selectedClothingItem) return;

    this.photosService.setMainClothingItemPhoto(this.selectedClothingItem.id, photo.id).subscribe({
      next: () => {
        if (this.selectedClothingItem) {
          this.selectedClothingItem.pictureUrl = photo.url;
          this.selectedClothingItem.clothingItemPhotos.forEach(p => {
            p.isMain = p.id === photo.id;
          });
        }
        this.cdr.markForCheck();
      },
      error: (err) => console.error('Error setting main photo', err)
    });
  }

  deletePhoto(photoId: string): void {
    if (!this.selectedClothingItem) return;

    this.photosService.deleteClothingItemPhoto(this.selectedClothingItem.id, photoId).subscribe({
      next: () => {
        if (this.selectedClothingItem) {
          this.selectedClothingItem.clothingItemPhotos = this.selectedClothingItem.clothingItemPhotos.filter(x => x.id !== photoId);
        }
        this.cdr.markForCheck();
      },
      error: (err) => console.error('Error deleting photo', err)
    });
  }
}
