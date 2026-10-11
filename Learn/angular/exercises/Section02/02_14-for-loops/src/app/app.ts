import { Component } from '@angular/core';

import { PLAYLIST, UP_NEXT } from './playlist-data';

@Component({
  imports: [],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  songs = PLAYLIST;
  upNext = UP_NEXT;

  // TODO Tasks 4 and 5
}
