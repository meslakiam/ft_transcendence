import { Component } from '@angular/core';

import { PlayerCard } from './player-card/player-card';
import { PLAYERS } from './players-data';

@Component({
  imports: [PlayerCard],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  players = PLAYERS;
}
