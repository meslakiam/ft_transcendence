import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
// > Import a header(navbar) components
import { HeaderComponent } from './layout/header/header.component';
import { FooterComponent } from './layout/footer/footer.component';

@Component({
  imports: [RouterOutlet, HeaderComponent, FooterComponent],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('client');

  constructor() {
	/*	> language layout
		ltr -> [en, fr]
		rtl -> [ar]
	*/
	document.documentElement.dir = 'ltr'
  }
}
