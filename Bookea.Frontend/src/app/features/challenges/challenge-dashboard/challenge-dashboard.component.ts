import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DecimalPipe } from '@angular/common';
import { ChallengeApiService } from '../services/challenge-api.service';
import { NotificationService } from '../../../core/services/notification.service';
import { ReadingChallenge, UpsertChallengeRequest } from '../../../core/models/challenge.models';
import { SpinnerComponent } from '../../../shared/components/spinner/spinner.component';

@Component({
  selector: 'app-challenge-dashboard',
  standalone: true,
  imports: [FormsModule, DecimalPipe, SpinnerComponent],
  templateUrl: './challenge-dashboard.component.html'
})
export class ChallengeDashboardComponent implements OnInit {
  private readonly challengeApi = inject(ChallengeApiService);
  private readonly notifications = inject(NotificationService);

  challenges: ReadingChallenge[] = [];
  loading = true;
  showForm = false;
  submitting = false;
  newChallenge: UpsertChallengeRequest = { year: new Date().getFullYear(), goalBooks: 12 };

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.challengeApi.getAll().subscribe({
      next: list => { this.challenges = list; this.loading = false; },
      error: () => { this.loading = false; }
    });
  }

  submitChallenge(): void {
    this.submitting = true;
    this.challengeApi.create(this.newChallenge).subscribe({
      next: () => {
        this.submitting = false;
        this.showForm = false;
        this.notifications.success($localize`:@@challenges.saved:Challenge created.`);
        this.load();
      },
      error: () => {
        this.submitting = false;
        this.notifications.error($localize`:@@challenges.saveError:Could not create challenge.`);
      }
    });
  }

  delete(id: number): void {
    this.challengeApi.delete(id).subscribe({
      next: () => {
        this.challenges = this.challenges.filter(c => c.id !== id);
        this.notifications.success($localize`:@@challenges.deleted:Challenge removed.`);
      },
      error: () => this.notifications.error($localize`:@@challenges.deleteError:Could not remove challenge.`)
    });
  }
}
