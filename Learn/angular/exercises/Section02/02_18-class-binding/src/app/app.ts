import { Component } from '@angular/core';

import { SEATS } from './seats-data';

@Component({
  imports: [],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  seats = SEATS;

  // TODO Tasks 2 to 4
}
