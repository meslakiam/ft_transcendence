import { Component, Input } from '@angular/core';

import { Song } from '../playlist-data';

@Component({
  imports: [],
  selector: 'app-song-item',
  styleUrl: './song-item.css',
  templateUrl: './song-item.html',
})
export class SongItem {
  @Input({ required: true }) song!: Song;
}
