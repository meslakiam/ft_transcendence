import { Component } from '@angular/core';
import { Header } from "./header/header"
import { Footer } from './footer/footer';
// without export class header we get error: NG1010: 'imports' must be an array of components, directives, pipes, or NgModules.
@Component({
  imports: [Header, Footer],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {}
