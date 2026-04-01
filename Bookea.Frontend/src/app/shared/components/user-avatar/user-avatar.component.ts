import { Component, Input } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-user-avatar',
  standalone: true,
  imports: [RouterLink],
  template: `
    <a [routerLink]="['/profile', userId]" class="text-decoration-none d-inline-flex align-items-center gap-2">
      @if (avatarUrl) {
        <img [src]="avatarUrl" [alt]="displayName"
             class="rounded-circle" [style.width.px]="size" [style.height.px]="size"
             style="object-fit:cover">
      } @else {
        <div class="rounded-circle bg-primary text-white d-flex align-items-center justify-content-center fw-bold"
             [style.width.px]="size" [style.height.px]="size" [style.font-size.px]="size * 0.4">
          {{ initials }}
        </div>
      }
      @if (showName) {
        <span class="fw-medium">{{ displayName }}</span>
      }
    </a>
  `
})
export class UserAvatarComponent {
  @Input({ required: true }) userId!: string;
  @Input() displayName = '';
  @Input() avatarUrl?: string;
  @Input() size = 36;
  @Input() showName = true;

  get initials(): string {
    return (this.displayName || '?').charAt(0).toUpperCase();
  }
}
