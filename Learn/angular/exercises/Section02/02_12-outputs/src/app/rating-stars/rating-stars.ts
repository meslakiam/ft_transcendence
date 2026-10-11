import { Component, Input } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-rating-stars',
  styleUrl: './rating-stars.css',
  templateUrl: './rating-stars.html',
})
export class RatingStars {
  @Input({ required: true }) label!: string;

  // TODO Task 1: the output and the method that emits it
}
