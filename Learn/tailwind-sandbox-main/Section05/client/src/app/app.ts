import { Component, signal } from '@angular/core';
import { ProjectList } from './project-list/project-list';
import { EmailSubscriptionCard } from './email-subscription-card/email-subscription-card';
import { ProjectType } from './types/projectsType';
import { AppService } from './app.service';
import { PricingCards } from './pricing-cards/pricing-cards';
import { Product } from './product/product';
import { Gallery } from './gallery/gallery';

@Component({
  imports: [ProjectList, EmailSubscriptionCard, PricingCards, Product, Gallery],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  constructor(public appService: AppService) {  }

  onStateChange(projectType: ProjectType) {
    this.appService.state.set(projectType);
  }
}
