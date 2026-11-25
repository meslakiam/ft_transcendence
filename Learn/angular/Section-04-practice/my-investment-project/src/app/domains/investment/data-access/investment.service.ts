import { computed, Service, signal } from '@angular/core';
import { calculateInvestmentResults } from '../util/investment-calc';
import { InvestmentData, InvestmentResult } from '../models/investment.model';

@Service()
export class InvestmentService {
  private data = signal<InvestmentData | null>(null);

  result = computed<InvestmentResult[] | null>(() => {
    const data = this.data();
    if (data === null)
      return null;
    return calculateInvestmentResults(data);
  })

  calculate(data: InvestmentData) {
    this.data.set(data);
  }
}
