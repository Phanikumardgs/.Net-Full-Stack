
import { Directive, ElementRef, Input, Renderer2 } from '@angular/core';

@Directive({
  selector: '[appTrendingMovie]',
  standalone: true
})
export class TrendingMovieDirective {

  @Input() set appTrendingMovie(rating: number) {

    if (rating >= 8.5) {

      this.renderer.setStyle(
        this.element.nativeElement,
        'border',
        '3px solid gold'
      );

      this.renderer.setStyle(
        this.element.nativeElement,
        'boxShadow',
        '0 0 12px gold'
      );

    } else {

      this.renderer.removeStyle(
        this.element.nativeElement,
        'border'
      );

      this.renderer.removeStyle(
        this.element.nativeElement,
        'boxShadow'
      );

    }
  }

  constructor(
    private element: ElementRef,
    private renderer: Renderer2
  ) {}
}
