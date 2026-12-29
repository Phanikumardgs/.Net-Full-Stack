import { Pipe, PipeTransform } from '@angular/core';
@Pipe({ name: 'shortDescription', standalone: true })
export class ShortDescriptionPipe implements PipeTransform {
  transform(value: string | null | undefined, limit = 150): string {
    if (!value) return 'No description available.';
    const plain = value.replace(/<[^>]*>/g, '').replace(/&nbsp;/g, ' ').replace(/&amp;/g, '&').trim();
    return plain.length > limit ? `${plain.slice(0, limit).trim()}...` : plain;
  }
}
