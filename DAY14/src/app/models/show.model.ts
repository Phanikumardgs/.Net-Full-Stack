export interface ShowImage {
  medium?: string | null;
  original?: string | null;
}

export interface Show {
  id: number;
  name: string;
  language: string | null;
  genres: string[];
  status: string | null;
  runtime: number | null;
  averageRuntime?: number | null;
  premiered: string | null;
  rating: { average: number | null } | null;
  image: ShowImage | null;
  summary: string | null;
  officialSite: string | null;
  url?: string;
}

export interface Episode {
  id: number;
  name: string;
  season: number;
  number: number | null;
  runtime: number | null;
  airdate: string | null;
  summary: string | null;
  image: ShowImage | null;
}
export interface SearchResult { score: number; show: Show; }
