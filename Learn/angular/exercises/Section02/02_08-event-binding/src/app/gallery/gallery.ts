import { Component } from '@angular/core';

import { PHOTOS } from '../photos-data';

@Component({
  imports: [],
  selector: 'app-gallery',
  styleUrl: './gallery.css',
  templateUrl: './gallery.html',
})
export class Gallery {
  photos = PHOTOS;
  currentIndex = 0;

  get currentPhoto() {
    return this.photos[this.currentIndex];
  }

  get imagePath() {
    return 'assets/photos/' + this.currentPhoto.file;
  }

  // TODO Tasks 1 to 5
}
