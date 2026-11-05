import { Component, input } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-image',
  styleUrl: './image.css',
  templateUrl: './image.html',
})
export class Image {
  likes = input.required<number>();
  shares = input.required<number>();
  imageUrl = input.required<string>();
}
