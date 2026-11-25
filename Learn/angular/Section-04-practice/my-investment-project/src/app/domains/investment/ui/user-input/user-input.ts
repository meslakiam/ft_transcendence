import { Component, output } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { InvestmentData } from '../../models/investment.model';

@Component({
  imports: [ FormsModule ],
  selector: 'app-user-input',
  styleUrl: './user-input.css',
  templateUrl: './user-input.html',
})
export class UserInput {
  data = new InvestmentData();
  calculate = output<InvestmentData>();

  onSubmit() {
    this.calculate.emit({...this.data});
  }
}
