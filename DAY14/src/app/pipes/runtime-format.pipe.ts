import { Pipe, PipeTransform } from '@angular/core';
@Pipe({ name: 'runtimeFormat', standalone: true })
export class RuntimeFormatPipe implements PipeTransform {
  transform(minutes: number | null | undefined): string {
    if (minutes == null || minutes <= 0) return 'Not available';
    const hours = Math.floor(minutes / 60);
    const mins = minutes % 60;
    if (!hours) return `${mins} mins`;
    if (!mins) return `${hours} ${hours === 1 ? 'hr' : 'hrs'}`;
    return `${hours} ${hours === 1 ? 'hr' : 'hrs'} ${mins} mins`;
  }
}
