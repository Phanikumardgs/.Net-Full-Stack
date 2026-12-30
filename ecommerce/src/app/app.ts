import { Component, signal } from '@angular/core';
import { CountPage } from './count-page/count-page';
import { RouterLink, RouterOutlet } from '@angular/router';


@Component({
  imports: [RouterLink, RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('ecommerce');
}
