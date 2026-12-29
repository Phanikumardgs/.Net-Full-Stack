import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Episode, SearchResult, Show } from '../models/show.model';

@Injectable({ providedIn: 'root' })
export class ShowService {
  private http = inject(HttpClient);
  private readonly api = 'https://api.tvmaze.com';

  getAllShows(): Observable<Show[]> {
    return this.http.get<Show[]>(`${this.api}/shows?page=0`);
  }

  getShowById(id: number): Observable<Show> {
    return this.http.get<Show>(`${this.api}/shows/${id}`);
  }

  searchShows(name: string): Observable<SearchResult[]> {
    return this.http.get<SearchResult[]>(`${this.api}/search/shows`, { params: { q: name } });
  }

  getEpisodesByShowId(id: number): Observable<Episode[]> {
    return this.http.get<Episode[]>(`${this.api}/shows/${id}/episodes`);
  }
}
