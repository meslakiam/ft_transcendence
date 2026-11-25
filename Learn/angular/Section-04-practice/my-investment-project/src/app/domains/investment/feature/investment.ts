import { Component, inject } from '@angular/core';
import { InvestmentResults } from '../ui/investment-results/investment-results';
import { UserInput } from '../ui/user-input/user-input';
import { InvestmentService } from '../data-access/investment.service';
import { InvestmentData } from '../models/investment.model';

@Component({
  imports: [InvestmentResults, UserInput],
  selector: 'app-investment',
  styleUrl: './investment.css',
  templateUrl: './investment.html',
})
export class Investment {
  private service = inject(InvestmentService);
  results = this.service.result;

  onCalculate(data: InvestmentData) {
    this.service.calculate(data);
  }
}
