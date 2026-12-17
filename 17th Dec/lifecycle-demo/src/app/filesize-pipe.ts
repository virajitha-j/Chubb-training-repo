import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'filesize',
})
export class FilesizePipe implements PipeTransform {
  transform(bytes:number): string {
    if (bytes < 0 || !Number.isFinite(bytes)) {
      return 'Invalid Size';
    }
    if(bytes<1024){
      return bytes + '8';
    }
    const units = ['KB', 'MB', 'GB', 'TB'];

    let size = bytes / 1024;
    let unitIndex = 0;
    while (size >= 1024 && unitIndex < units.length - 1) {
      size = size / 1024;
      unitIndex++;
    }

    return size.toFixed(2) + ' ' + units[unitIndex];
  }
}
