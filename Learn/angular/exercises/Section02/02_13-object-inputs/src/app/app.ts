import { Component } from '@angular/core';

import { ContactDetails } from './contact-details/contact-details';
import { CONTACTS } from './contacts-data';

@Component({
  imports: [ContactDetails],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  contacts = CONTACTS;

  // TODO Task 3
}
