import { Component } from '@angular/core';

import { WeatherCard } from './weather-card/weather-card';
import { CITIES } from './weather-data';

@Component({
  imports: [WeatherCard],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  cities = CITIES;
}
