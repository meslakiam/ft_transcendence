import { Component } from '@angular/core';

import { NewExpense } from './expenses/new-expense/new-expense';
import { EXPENSES } from './expenses/expenses-data';

@Component({
  imports: [NewExpense],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  expenses = EXPENSES;

  get total() {
    return this.expenses.reduce((sum, expense) => sum + expense.amount, 0).toFixed(2);
  }

  // TODO Task 4
}
