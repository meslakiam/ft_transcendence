import { Component, inject, signal } from '@angular/core';
import { InvestmentService } from '../investment.service';

@Component({
  selector: 'app-user-input',
  styleUrl: './user-input.css',
  templateUrl: './user-input.html',
  standalone: false
})
export class UserInput {
  investmentService = inject(InvestmentService);

  enteredInitialInvestment = signal(0);
  enteredAnnualInvestment = signal(0);
  enteredExpectedReturn = signal(5);
  enteredDuration = signal(10);

  onSubmit() {
    this.investmentService.calculateInvestmentResults({
      annualInvestment: this.enteredAnnualInvestment(),
      duration: this.enteredDuration(),
      expectedReturn: this.enteredExpectedReturn(),
      initialInvestment: this.enteredInitialInvestment()
    });
  }
}
