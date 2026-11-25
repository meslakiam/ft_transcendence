import { Component, inject } from '@angular/core';
import { InvestmentService } from '../investment.service';

@Component({
  selector: 'app-invetment-results',
  styleUrl: './invetment-results.css',
  templateUrl: './invetment-results.html',
  standalone: false
})
export class InvetmentResults {
  investmentService = inject(InvestmentService);

  get results() {
    return this.investmentService.resultData();
  }
}
