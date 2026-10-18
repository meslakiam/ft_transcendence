import { Component, signal } from '@angular/core';
import { MatIcon } from '@angular/material/icon';
import { MatBadge } from '@angular/material/badge';
import { MatButton } from '@angular/material/button';

@Component({
  imports: [MatIcon, MatBadge, MatButton],
  selector: 'app-header',
  styleUrl: './header.css',
  templateUrl: './header.html',
})
export class Header {
  cartProductCount = signal(10);
  isMenuOpen = signal(false);
  isDarkMode = signal(document.documentElement.classList.contains('dark'));
  private smallScreenQuery = window.matchMedia('(width < 80rem)');      // same breakpoint as Tailwind's xl: (1280px)
  isSmallScreen = signal(this.smallScreenQuery.matches);

  constructor() {
    this.smallScreenQuery.addEventListener('change', (event) => {
      this.isSmallScreen.set(event.matches);
      this.isMenuOpen.set(false);
    });
  }

  onToggleTheme() {
    this.isDarkMode.set(!this.isDarkMode());
    document.documentElement.classList.toggle('dark', this.isDarkMode());
    localStorage.setItem('theme', this.isDarkMode() ? 'dark' : 'light');
  }

  onToggleMenu() {
    this.isMenuOpen.set(!this.isMenuOpen());
  }

  onCloseMenu() {
    this.isMenuOpen.set(false);
  }
}
