import { Component, input, signal } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-pricing-card',
  styleUrl: './pricing-card.css',
  templateUrl: './pricing-card.html',
})
export class PricingCard {
  options = input.required<Array<string>>();
  name = input.required<string>();
  storageSize = input.required<string>();
  price = input.required<number>();
  isActive = input.required<'active' | ''>();
}
