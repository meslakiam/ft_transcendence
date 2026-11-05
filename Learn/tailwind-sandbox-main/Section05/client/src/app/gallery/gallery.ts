import { Component } from '@angular/core';
import { BackButton } from '../back-button/back-button';

@Component({
  imports: [BackButton],
  selector: 'app-gallery',
  styleUrl: './gallery.css',
  templateUrl: './gallery.html',
})
export class Gallery {}
