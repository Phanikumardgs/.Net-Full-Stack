import { Component, Input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Show } from '../../models/show.model';
import { GenreFormatPipe } from '../../pipes/genre-format.pipe';
import { RuntimeFormatPipe } from '../../pipes/runtime-format.pipe';
import { RatingStatusPipe } from '../../pipes/rating-status.pipe';
import { ShowStatusPipe } from '../../pipes/show-status.pipe';

@Component({
  selector: 'app-show-card', standalone: true,
  imports: [RouterLink, GenreFormatPipe, RuntimeFormatPipe, RatingStatusPipe, ShowStatusPipe],
  templateUrl: './show-card.html'
})
export class ShowCard {
  @Input({ required: true }) show!: Show;
  get rating(): number | null { return this.show?.rating?.average ?? null; }
  get imageUrl(): string { return this.show?.image?.medium || 'https://placehold.co/400x560?text=No+Image'; }
}
