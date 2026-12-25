import {FileUploader} from 'ng2-file-upload';
import {ToastService} from '../core/services/toast.service';
import {showUploadErrors} from './upload-errors';

describe('showUploadErrors', () => {
  const toast = {error: vi.fn()};
  let uploader: FileUploader;

  beforeEach(() => {
    toast.error.mockReset();
    uploader = new FileUploader({url: '/upload', allowedFileType: ['image'], maxFileSize: 1024});
    showUploadErrors(uploader, toast as unknown as ToastService);
  });

  it("shows the server's reason when an upload is refused", () => {
    const problem = JSON.stringify({status: 400, detail: 'Invalid image file', code: 'photos.upload-failed'});

    uploader.onErrorItem({file: {name: 'cat.png'}} as never, problem, 400, {});

    expect(toast.error).toHaveBeenCalledWith('Invalid image file', 'cat.png');
  });

  it('still explains a failure without a readable answer', () => {
    uploader.onErrorItem({file: {name: 'cat.png'}} as never, '', 0, {});

    expect(toast.error).toHaveBeenCalledWith('The upload failed. Please try again.', 'cat.png');
  });

  it('says why a file was not accepted into the queue', () => {
    uploader.addToQueue([
      new File(['text'], 'notes.txt', {type: 'text/plain'}),
      new File([new Uint8Array(2048)], 'huge.png', {type: 'image/png'})
    ]);

    expect(toast.error).toHaveBeenCalledWith('Only images can be uploaded.', 'notes.txt');
    expect(toast.error).toHaveBeenCalledWith('The file is larger than 10 MB.', 'huge.png');
    expect(uploader.queue).toHaveLength(0);
  });
});
