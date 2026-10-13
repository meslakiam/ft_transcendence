import { Component } from '@angular/core';
import { Header } from './header/header';
import { Lineup } from './lineup/lineup';
import { Footer } from './footer/footer';
import { Tickets } from './tickets/tickets';

@Component({
  imports: [Header, Lineup, Footer, Tickets],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {}
