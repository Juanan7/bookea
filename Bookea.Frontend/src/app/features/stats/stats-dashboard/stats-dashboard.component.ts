import { Component, OnInit, inject } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { StatsApiService } from '../services/stats-api.service';
import { ReadingStats, YearStat, GenreStat } from '../../../core/models/stats.models';
import { SpinnerComponent } from '../../../shared/components/spinner/spinner.component';

@Component({
  selector: 'app-stats-dashboard',
  standalone: true,
  imports: [DecimalPipe, SpinnerComponent],
  templateUrl: './stats-dashboard.component.html'
})
export class StatsDashboardComponent implements OnInit {
  private readonly statsApi = inject(StatsApiService);

  stats: ReadingStats | null = null;
  byYear: YearStat[] = [];
  byGenre: GenreStat[] = [];
  loading = true;

  ngOnInit(): void {
    this.statsApi.getMine().subscribe({
      next: s => { this.stats = s; this.loading = false; },
      error: () => { this.loading = false; }
    });
    this.statsApi.getByYear().subscribe(list => this.byYear = list);
    this.statsApi.getByGenre().subscribe(list => this.byGenre = list.slice(0, 5));
  }
}
