import { Component } from '@angular/core';

import { RECIPES } from './recipes/recipes-data';

@Component({
  imports: [],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  recipes = RECIPES;
  categories = ['breakfast', 'lunch', 'dessert', 'drinks'];
}
