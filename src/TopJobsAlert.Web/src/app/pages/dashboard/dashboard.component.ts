import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { TriggerService } from '../../services/trigger.service';
import { TriggerDto } from '../../models';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  triggers: TriggerDto[] = [];
  loading = true;

  constructor(private triggerService: TriggerService) {}

  ngOnInit(): void {
    this.loadTriggers();
  }

  loadTriggers(): void {
    this.triggerService.getAll().subscribe({
      next: (triggers) => {
        this.triggers = triggers;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
      }
    });
  }

  toggleTrigger(trigger: TriggerDto): void {
    this.triggerService.toggle(trigger.id).subscribe({
      next: (result) => {
        trigger.isActive = result.isActive;
      }
    });
  }

  deleteTrigger(trigger: TriggerDto): void {
    if (!confirm(`Are you sure you want to delete "${trigger.name}"?`)) return;

    this.triggerService.delete(trigger.id).subscribe({
      next: () => {
        this.triggers = this.triggers.filter(t => t.id !== trigger.id);
      }
    });
  }

  getFrequencyLabel(cron: string): string {
    if (cron === '0 */6 * * *') return 'Every 6 Hours';
    if (cron === '0 */12 * * *') return 'Every 12 Hours';
    if (cron === '0 8 * * *') return 'Daily';
    return cron;
  }
}
