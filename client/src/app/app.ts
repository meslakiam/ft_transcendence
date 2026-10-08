import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
// > Import a header(navbar) components
import { HeaderComponent } from './layout/header/header.component';
import { ShopComponent } from './features/shop/shop.component';
import { MatSidenavContainer } from '@angular/material/sidenav';
// import { FooterComponent } from './layout/footer/footer.component';
// import { HttpClient } from '@angular/common/http';
// import { Product } from './shared/models/product';
// import { Pagination } from './shared/models/pagination';
// import { ShopService } from './core/services/shop.service';

@Component({
  imports: [RouterOutlet, HeaderComponent, ShopComponent, MatSidenavContainer],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  // TODO: KNOW
  protected readonly title = signal('client');

  constructor() {
	/*	> language layout
		ltr -> [en, fr]
		rtl -> [ar]
	*/
	document.documentElement.dir = 'ltr'
  }
}
