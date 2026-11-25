export class InvestmentData {
  initialInvestment: number = 0;
  duration: number = 0;
  expectedReturn: number = 0;
  annualInvestment: number = 0;
}

export interface InvestmentResult {
  year: number;
  interest: number;
  valueEndOfYear: number;
  annualInvestment: number;
  totalInterest: number;
  totalAmountInvested: number;
}
