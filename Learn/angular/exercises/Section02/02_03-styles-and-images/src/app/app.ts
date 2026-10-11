import { Component } from '@angular/core';

import { Postcard } from './postcard/postcard';

@Component({
  imports: [Postcard],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {}
