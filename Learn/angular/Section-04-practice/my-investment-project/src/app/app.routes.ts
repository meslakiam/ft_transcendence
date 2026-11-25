import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: "",
    loadComponent:() => import('./domains/investment')
      .then(m => m.Investment)
  }
];
