import { Component, ChangeDetectionStrategy, computed, inject, signal } from '@angular/core';
import { FileUploader, FileDropDirective, FileSelectDirective } from 'ng2-file-upload';
import {AccountService} from '../../account/account.service';
import {PhotosService} from '../../core/services/photos.service';
import {UserPhoto} from '../../shared/models/user-photo';
import {environment} from '../../../environments/environment';
import { MatCard, MatCardContent, MatCardImage, MatCardActions } from '@angular/material/card';
import { DecimalPipe } from '@angular/common';
import { MatButton } from '@angular/material/button';
import { MatIcon } from '@angular/material/icon';
import { MatTable, MatColumnDef, MatHeaderCellDef, MatHeaderCell, MatCellDef, MatCell, MatHeaderRowDef, MatHeaderRow, MatRowDef, MatRow } from '@angular/material/table';
import { MatProgressBar } from '@angular/material/progress-bar';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-user-editor',
    templateUrl: './user-editor.component.html',
    styleUrls: ['./user-editor.component.sass'],
    imports: [MatCard, MatCardContent, MatCardImage, MatCardActions, MatButton, FileDropDirective, MatIcon, FileSelectDirective, MatTable, MatColumnDef, MatHeaderCellDef, MatHeaderCell, MatCellDef, MatCell, MatHeaderRowDef, MatHeaderRow, MatRowDef, MatRow, MatProgressBar, DecimalPipe]
})
export class UserEditorComponent {
  private readonly photosService = inject(PhotosService);
  private readonly accountService = inject(AccountService);

  /** Photos shown on the page; the signed-in user in AccountService is refreshed after each change. */
  readonly photos = signal<UserPhoto[]>(this.accountService.currentUser()?.userPhotos ?? []);
  readonly hasBaseDropZoneOver = signal(false);
  /** Bumped from the uploader's XHR callbacks so the OnPush view re-reads queue and progress. */
  private readonly uploadTick = signal(0);
  readonly uploader = this.createUploader();
  // New array each time so the table notices queue changes made inside ng2-file-upload.
  readonly queue = computed(() => (this.uploadTick(), [...(this.uploader?.queue ?? [])]));
  readonly progress = computed(() => (this.uploadTick(), this.uploader?.progress ?? 0));

  fileOverBase(isOver: boolean): void {
    this.hasBaseDropZoneOver.set(isOver);
  }

  setMainPhoto(photo: UserPhoto): void {
    this.photosService.setMainUserPhoto(photo.id).subscribe(() => {
      this.photos.update(list => list.map(p => ({...p, isMain: p.id === photo.id})));
      this.refreshProfile();
    });
  }

  deletePhoto(photoId: string): void {
    this.photosService.deleteUserPhoto(photoId).subscribe(() => {
      this.photos.update(list => list.filter(p => p.id !== photoId));
      this.refreshProfile();
    });
  }

  private createUploader(): FileUploader | undefined {
    const token = this.accountService.currentUser()?.token;
    if (!token) return undefined;

    const uploader = new FileUploader({
      url: environment.apiUrl + 'photos/user',
      authToken: 'Bearer ' + token,
      isHTML5: true,
      allowedFileType: ['image'],
      removeAfterUpload: true,
      autoUpload: false,
      maxFileSize: 10 * 1024 * 1024
    });

    const refresh = () => this.uploadTick.update(n => n + 1);
    uploader.onAfterAddingFile = file => {
      file.withCredentials = false;
      refresh();
    };
    uploader.onProgressAll = refresh;
    uploader.onCompleteAll = refresh;
    uploader.onSuccessItem = (_item, response) => {
      if (!response) return;
      this.photos.update(list => [...list, JSON.parse(response) as UserPhoto]);
      this.refreshProfile();
    };

    return uploader;
  }

  /** Keeps the header avatar and stored profile in step with the photo changes. */
  private refreshProfile(): void {
    this.accountService.refreshCurrentUser().subscribe();
  }
}