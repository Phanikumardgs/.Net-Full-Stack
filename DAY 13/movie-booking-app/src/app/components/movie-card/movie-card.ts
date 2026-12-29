
import {
  Component,
  Input,
  Output,
  EventEmitter
} from '@angular/core';

import { CommonModule } from '@angular/common';

import { MovieHighlightDirective } from '../../directives/movie-highlight.directive';

import { TrendingMovieDirective } from '../../directives/trending-movie.directive';

import { DiscountPipe } from '../../pipes/discount-pipe';

@Component({
  selector: 'app-movie-card',
  standalone: true,
  imports: [
    CommonModule,
    MovieHighlightDirective,
    TrendingMovieDirective,
    DiscountPipe
  ],
  templateUrl: './movie-card.html',
  styleUrl: './movie-card.css'
})
export class MovieCard {

  @Input() movie: any;

  @Output() bookTicket = new EventEmitter<number>();

  book(): void {
    this.bookTicket.emit(this.movie.id);
  }

}
