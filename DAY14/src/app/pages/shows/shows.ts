import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ShowService } from '../../services/show.service';
import { Show } from '../../models/show.model';
import { ShowCard } from '../../components/show-card/show-card';

@Component({
  selector: 'app-shows', standalone: true, imports: [CommonModule, FormsModule, ShowCard],
  templateUrl: './shows.html'
})
export class Shows implements OnInit {
  private showService = inject(ShowService);
  shows: Show[] = [];
  loading = true;
  error = '';
  searchTerm = '';
  language = '';
  genre = '';
  status = '';
  minimumRating = '';
  private searchMode = false;

  ngOnInit(): void { this.loadShows(); }

  loadShows(): void {
    this.loading = true; this.error = ''; this.searchMode = false;
    this.showService.getAllShows().subscribe({
      next: data => { this.shows = data ?? []; this.loading = false; },
      error: () => { this.error = 'Unable to load TV shows. Please check your internet connection and try again.'; this.loading = false; }
    });
  }

  search(): void {
    const term = this.searchTerm.trim();
    if (!term) { this.loadShows(); return; }
    this.loading = true; this.error = ''; this.searchMode = true;
    this.showService.searchShows(term).subscribe({
      next: results => { this.shows = (results ?? []).map(item => item.show); this.loading = false; },
      error: () => { this.error = 'Search failed. Please try again.'; this.loading = false; }
    });
  }

  get languages(): string[] {
    return [...new Set(this.shows.map(s => s.language).filter((x): x is string => !!x))].sort();
  }
  get genres(): string[] {
    return [...new Set(this.shows.flatMap(s => s.genres || []))].sort();
  }
  get filteredShows(): Show[] {
    return this.shows.filter(show => {
      const rating = show.rating?.average ?? 0;
      return (!this.language || show.language === this.language)
        && (!this.genre || (show.genres || []).includes(this.genre))
        && (!this.status || show.status === this.status)
        && (!this.minimumRating || rating >= Number(this.minimumRating));
    });
  }
  clearFilters(): void { this.language = ''; this.genre = ''; this.status = ''; this.minimumRating = ''; }
}
