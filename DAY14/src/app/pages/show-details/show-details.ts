import { Component, OnInit, inject } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ShowService } from '../../services/show.service';
import { Show } from '../../models/show.model';
import { GenreFormatPipe } from '../../pipes/genre-format.pipe';
import { RuntimeFormatPipe } from '../../pipes/runtime-format.pipe';
import { RatingStatusPipe } from '../../pipes/rating-status.pipe';
import { ShowStatusPipe } from '../../pipes/show-status.pipe';
import { ShortDescriptionPipe } from '../../pipes/short-description.pipe';

@Component({
  selector: 'app-show-details', standalone: true,
  imports: [CommonModule, DatePipe, RouterLink, GenreFormatPipe, RuntimeFormatPipe, RatingStatusPipe, ShowStatusPipe, ShortDescriptionPipe],
  templateUrl: './show-details.html'
})
export class ShowDetails implements OnInit {
  private route = inject(ActivatedRoute);
  private service = inject(ShowService);
  show: Show | null = null;
  loading = true;
  error = '';
  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.service.getShowById(id).subscribe({
      next: data => { this.show = data; this.loading = false; },
      error: () => { this.error = 'Unable to load show details.'; this.loading = false; }
    });
  }
  get imageUrl(): string { return this.show?.image?.original || this.show?.image?.medium || 'https://placehold.co/500x700?text=No+Image'; }
}
