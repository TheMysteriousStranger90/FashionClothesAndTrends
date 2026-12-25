import {FileUploader} from 'ng2-file-upload';
import {ToastService} from '../core/services/toast.service';
import {ApiError} from './models/problem-details';

const REJECTED: Record<string, string> = {
  fileType: 'Only images can be uploaded.',
  fileSize: 'The file is larger than 10 MB.'
};

/** ng2-file-upload sends its own requests, past the error interceptor, and drops unsuitable files silently. */
export function showUploadErrors(uploader: FileUploader, toast: ToastService): void {
  uploader.onErrorItem = (item, response, status) =>
    toast.error(ApiError.fromResponse(status, parseJson(response), 'The upload failed. Please try again.').message,
      item.file.name);

  uploader.onWhenAddingFileFailed = (file, filter: {name: string}) =>
    toast.error(REJECTED[filter.name] ?? 'This file cannot be uploaded.', file.name);
}

function parseJson(text: string): unknown {
  try {
    return JSON.parse(text);
  } catch {
    return undefined;
  }
}
