import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
// > Import a header(navbar) components
import { HeaderComponent } from './layout/header/header.component'

@Component({
  imports: [RouterOutlet, HeaderComponent],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('client');
}
