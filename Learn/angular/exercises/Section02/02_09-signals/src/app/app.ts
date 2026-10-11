import { Component } from '@angular/core';

import { WaterTracker } from './water-tracker/water-tracker';

@Component({
  imports: [WaterTracker],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {}
