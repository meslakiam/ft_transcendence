import { Component, input, signal } from '@angular/core';
import { AppService } from '../app.service';

@Component({
  imports: [],
  selector: 'app-back-button',
  styleUrl: './back-button.css',
  templateUrl: './back-button.html',
})
export class BackButton {
  constructor(private appService: AppService) {  }
  bgColor = input('');
  textColor = input('');
  hoverColor = input('');
}
