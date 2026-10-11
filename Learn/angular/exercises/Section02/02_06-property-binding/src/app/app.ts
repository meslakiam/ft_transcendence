import { Component } from '@angular/core';

import { PetCard } from './pet-card/pet-card';

@Component({
  imports: [PetCard],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {}
