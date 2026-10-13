import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-closed-sign',
  styleUrl: './closed-sign.css',
  //when we have a template with 3 lines/elements at max we need to split it to an component-name.html
  template: '<p class="closed">🔒 Sunny Bakery is closed today. See you tomorrow!</p><p>Open again tomorrow at 7:00</p>',
})
export class ClosedSign {}
