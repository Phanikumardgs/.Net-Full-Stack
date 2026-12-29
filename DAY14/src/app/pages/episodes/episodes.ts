import { Component, OnInit, inject } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ShowService } from '../../services/show.service';
import { Episode, Show } from '../../models/show.model';
import { RuntimeFormatPipe } from '../../pipes/runtime-format.pipe';
import { ShortDescriptionPipe } from '../../pipes/short-description.pipe';

@Component({
  selector: 'app-episodes', standalone: true,
  imports: [CommonModule, FormsModule, DatePipe, RouterLink, RuntimeFormatPipe, ShortDescriptionPipe],
  templateUrl: './episodes.html'
})
export class Episodes implements OnInit {
  private route = inject(ActivatedRoute);
  private service = inject(ShowService);
  episodes: Episode[] = [];
  show: Show | null = null;
  selectedSeason = '';
  loading = true;
  error = '';
  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.service.getShowById(id).subscribe({ next: data => this.show = data, error: () => {} });
    this.service.getEpisodesByShowId(id).subscribe({
      next: data => { this.episodes = data ?? []; this.loading = false; },
      error: () => { this.error = 'Unable to load episodes.'; this.loading = false; }
    });
  }
  get seasons(): number[] { return [...new Set(this.episodes.map(e => e.season))].sort((a,b) => a-b); }
  get filteredEpisodes(): Episode[] { return this.selectedSeason ? this.episodes.filter(e => e.season === Number(this.selectedSeason)) : this.episodes; }
  imageFor(episode: Episode): string { return episode.image?.medium || 'https://placehold.co/400x225?text=Episode'; }
}
