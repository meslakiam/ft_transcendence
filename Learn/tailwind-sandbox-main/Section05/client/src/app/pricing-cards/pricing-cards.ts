import { Component } from '@angular/core';
import { BackButton } from '../back-button/back-button';
import { PricingCard } from '../pricing-card/pricing-card';

@Component({
  imports: [BackButton, PricingCard],
  selector: 'app-pricing-cards',
  styleUrl: './pricing-cards.css',
  templateUrl: './pricing-cards.html',
})
export class PricingCards {}
