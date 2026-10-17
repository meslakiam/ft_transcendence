import { Component } from '@angular/core';
import { AppService } from '../app.service';
import { BackButton } from '../back-button/back-button';

@Component({
  imports: [BackButton],
  selector: 'app-email-subscription-card',
  styleUrl: './email-subscription-card.css',
  templateUrl: './email-subscription-card.html',
})
export class EmailSubscriptionCard {
  constructor(private appService: AppService) {  }
}
