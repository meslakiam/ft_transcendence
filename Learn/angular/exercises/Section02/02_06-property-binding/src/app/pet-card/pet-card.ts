import { Component } from '@angular/core';

import { PET_OF_THE_WEEK } from '../pets-data';
// import { NEXT_PET } from '../pets-data';

@Component({
  imports: [],
  selector: 'app-pet-card',
  styleUrl: './pet-card.css',
  templateUrl: './pet-card.html',
})
export class PetCard {
  pet = PET_OF_THE_WEEK;
  // pet = NEXT_PET;
}
