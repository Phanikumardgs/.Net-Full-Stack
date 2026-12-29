
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { MovieCard } from '../movie-card/movie-card';

interface Movie {
  id: number;
  name: string;
  poster: string;
  language: string;
  genre: string;
  description: string;
  releaseDate: string;
  duration: number;
  price: number;
  discount: number;
  rating: number;
  seats: number;
  totalSeats: number;
  status: string;
}

@Component({
  selector: 'app-movies',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MovieCard
  ],
  templateUrl: './movies.html',
  styleUrl: './movies.css'
})
export class Movies {

  selectedLanguage = 'All';
  selectedStatus = 'All';

  showTimings: string[] = [
    '10:00 AM',
    '1:30 PM',
    '4:30 PM',
    '7:30 PM'
  ];

  movies: Movie[] = [

    {
      id: 1,
      name: 'RRR',
      poster: 'https://m.media-amazon.com/images/M/MV5BODUwNDNjYzctODUxNy00ZTA2LWIyYTEtMDc5Y2E5ZjBmNTMzXkEyXkFqcGdeQXVyODE5NzE3OTE%40._V1_FMjpg_UX1000_.jpg',
      language: 'Telugu',
      genre: 'Action Drama',
      description: 'A fictional story about two legendary revolutionaries and their journey to fight for their country.',
      releaseDate: '2022-03-25',
      duration: 187,
      price: 250,
      discount: 0.20,
      rating: 8.8,
      seats: 50,
      totalSeats: 100,
      status: 'Now Showing'
    },

    {
      id: 2,
      name: 'Pushpa 2',
      poster: 'https://m.media-amazon.com/images/M/MV5BZjJmMjJmYWMtNTQyYy00NzcxLWE5N2EtMTY5NjRhMGZmYjNlXkEyXkFqcGc%40._V1_.jpg',
      language: 'Telugu',
      genre: 'Action Thriller',
      description: 'Pushpa Raj continues his journey in the red sandalwood smuggling world.',
      releaseDate: '2024-12-05',
      duration: 200,
      price: 300,
      discount: 0.10,
      rating: 8.5,
      seats: 30,
      totalSeats: 100,
      status: 'Now Showing'
    },

    {
      id: 3,
      name: 'Jersey',
      poster: 'https://m.media-amazon.com/images/M/MV5BOTcwOGU3MjctZTM5Zi00NmRmLWE5MjUtOGRkMDFjNzMzMTg4XkEyXkFqcGc%40._V1_FMjpg_UX1000_.jpg',
      language: 'Telugu',
      genre: 'Sports Drama',
      description: 'A talented but unsuccessful cricketer decides to return to cricket to fulfil his sons wish.',
      releaseDate: '2019-04-19',
      duration: 157,
      price: 200,
      discount: 0.15,
      rating: 9.0,
      seats: 0,
      totalSeats: 100,
      status: 'Housefull'
    },

    {
      id: 4,
      name: 'Salaar',
      poster: 'https://m.media-amazon.com/images/M/MV5BYjc4ZmJkYmMtZDBjZi00MTYyLWIxNDctMTU2ODI3OWRiNTc5XkEyXkFqcGc%40._V1_.jpg',
      language: 'Telugu',
      genre: 'Action',
      description: 'Two friends become enemies because of unexpected circumstances.',
      releaseDate: '2023-12-22',
      duration: 175,
      price: 280,
      discount: 0.25,
      rating: 7.8,
      seats: 60,
      totalSeats: 100,
      status: 'Now Showing'
    },

    {
  id: 5,
  name: 'KGF 2',
  poster: 'https://www.impawards.com/intl/india/2022/posters/kgf_chapter_two_ver7_xlg.jpg',
  language: 'Kannada',
  genre: 'Action Drama',
  description: 'Rocky rises to power and fights his enemies to control the Kolar Gold Fields.',
  releaseDate: '14-04-2022',
  duration: 168,
  price: 250,
  discount: 10,
  rating: 8.4,
  seats: 50,
  totalSeats: 100,
  status: 'Now Showing'
},

    {
      id: 6,
      name: 'Avengers Endgame',
      poster: 'https://media.vogue.mx/photos/5cc326b7224e5635d0ca74b9/master/pass/avengers-endgame.jpg',
      language: 'English',
      genre: 'Science Fiction',
      description: 'The Avengers assemble again to reverse the damage caused by Thanos.',
      releaseDate: '2019-04-26',
      duration: 181,
      price: 350,
      discount: 0.20,
      rating: 8.4,
      seats: 75,
      totalSeats: 100,
      status: 'Now Showing'
    },

    {
      id: 7,
      name: 'Kalki 2898 AD',
      poster: 'https://www.hindustantimes.com/ht-img/img/2024/04/27/optimize/kalki_1714219826036_1714219835628.jpg',
      language: 'Telugu',
      genre: 'Science Fiction',
      description: 'A futuristic story inspired by Indian mythology about the arrival of Kalki.',
      releaseDate: '2024-06-27',
      duration: 181,
      price: 300,
      discount: 0.15,
      rating: 8.0,
      seats: 100,
      totalSeats: 100,
      status: 'Coming Soon'
    },

    {
      id: 8,
      name: 'Devara',
      poster: 'https://m.media-amazon.com/images/M/MV5BZWEwNmYwYTAtMmQxYS00ZTgwLWE0NmUtNGIwZDEyZmYwN2EwXkEyXkFqcGc%40._V1_FMjpg_UX1000_.jpg',
      language: 'Telugu',
      genre: 'Action Thriller',
      description: 'A coastal village story involving courage, power and a mysterious protector.',
      releaseDate: '2024-09-27',
      duration: 178,
      price: 250,
      discount: 0.10,
      rating: 4.5,
      seats: 100,
      totalSeats: 100,
      status: 'Coming Soon'
    }

  ];

  get languages(): string[] {

    return [
      ...new Set(
        this.movies.map(movie => movie.language)
      )
    ];

  }

  get filteredMovies(): Movie[] {

    return this.movies.filter(movie => {

      const languageMatch =
        this.selectedLanguage === 'All' ||
        movie.language === this.selectedLanguage;

      const statusMatch =
        this.selectedStatus === 'All' ||
        movie.status === this.selectedStatus;

      return languageMatch && statusMatch;

    });

  }

  bookMovie(movieId: number): void {

    const movie = this.movies.find(
      m => m.id === movieId
    );

    if (
      movie &&
      movie.seats > 0 &&
      movie.status === 'Now Showing'
    ) {

      movie.seats--;

      if (movie.seats === 0) {
        movie.status = 'Housefull';
      }

      alert(
        'Ticket booked successfully for ' + movie.name
      );

    }

  }

  selectedMovie: Movie | null = null;

  selectMovie(movie: Movie): void {

    this.selectedMovie = movie;

  }

}
