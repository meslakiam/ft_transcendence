import { Component } from '@angular/core';
// TODO: NEED TO KNOW
// Routing:
import { RouterLink } from '@angular/router';
// Material:
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatBadgeModule } from '@angular/material/badge';
// Transloco:
import { TranslocoPipe } from '@jsverse/transloco';
// -------------------------------------------------------

// TODO: what is directive ???

@Component({
  // -------------------------------------------------------
  // WHAT AND WHY INCLUDING 'RouterLink', 'TranslocoPipe,
  imports: [RouterLink, MatButtonModule, MatIconModule, MatBadgeModule, TranslocoPipe],
  // -------------------------------------------------------

  selector: 'app-header',
  styleUrl: './header.component.css',
  templateUrl: './header.component.html',
})
export class HeaderComponent {}
