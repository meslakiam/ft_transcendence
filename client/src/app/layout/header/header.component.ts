import { Component } from '@angular/core';
// TODO: NEED TO KNOW
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatBadgeModule } from '@angular/material/badge';
// -------------------------------------------------------

// TODO: what is directive ???

@Component({
  // -------------------------------------------------------
  imports: [RouterLink, MatButtonModule, MatIconModule, MatBadgeModule], // WHAT AND WHY INCLUDING 'RouterLink'
  // -------------------------------------------------------

  selector: 'app-header',
  styleUrl: './header.component.css',
  templateUrl: './header.component.html',
})
export class HeaderComponent {}
