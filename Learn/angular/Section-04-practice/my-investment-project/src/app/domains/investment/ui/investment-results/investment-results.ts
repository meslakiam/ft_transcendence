import { Component, input } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { InvestmentResult } from '../../models/investment.model';

@Component({
  imports: [CurrencyPipe],
  selector: 'app-investment-results',
  styleUrl: './investment-results.css',
  templateUrl: './investment-results.html',
})
export class InvestmentResults {
  results = input.required<InvestmentResult[] | null>();
}
