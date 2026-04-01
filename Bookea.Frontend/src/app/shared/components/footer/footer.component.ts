import { Component } from '@angular/core';

@Component({
  selector: 'app-footer',
  standalone: true,
  template: `
    <footer class="footer bg-dark text-light py-4 mt-5">
      <div class="container text-center">
        <span i18n="@@footer.copy">&copy; {{ year }} Bookea. All rights reserved.</span>
      </div>
    </footer>
  `
})
export class FooterComponent {
  readonly year = new Date().getFullYear();
}
