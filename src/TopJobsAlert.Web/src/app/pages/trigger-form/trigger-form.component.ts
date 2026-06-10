import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { TriggerService } from '../../services/trigger.service';
import { CategoryService } from '../../services/category.service';
import { CategoryDto, FilterDto, TriggerFrequency, TriggerDto } from '../../models';

@Component({
  selector: 'app-trigger-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './trigger-form.component.html',
  styleUrl: './trigger-form.component.scss'
})
export class TriggerFormComponent implements OnInit {
  form: FormGroup;
  categories: CategoryDto[] = [];
  filters: FilterDto[] = [];
  frequencies = [
    { value: TriggerFrequency.Every6Hours, label: 'Every 6 Hours' },
    { value: TriggerFrequency.Every12Hours, label: 'Every 12 Hours' },
    { value: TriggerFrequency.Daily, label: 'Daily (8 AM UTC)' }
  ];
  isEditMode = false;
  triggerId: string | null = null;
  loading = true;
  saving = false;
  error = '';

  constructor(
    private fb: FormBuilder,
    private triggerService: TriggerService,
    private categoryService: CategoryService,
    private route: ActivatedRoute,
    private router: Router
  ) {
    this.form = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(3)]],
      frequency: [TriggerFrequency.Daily, Validators.required],
      categoryIds: [[] as number[]],
      filterIds: [[] as number[]]
    });
  }

  ngOnInit(): void {
    this.triggerId = this.route.snapshot.paramMap.get('id');
    this.isEditMode = !!this.triggerId;

    forkJoin({
      categories: this.categoryService.getCategories(),
      filters: this.categoryService.getFilters()
    }).subscribe({
      next: ({ categories, filters }) => {
        this.categories = categories;
        this.filters = filters;

        if (this.isEditMode && this.triggerId) {
          this.loadTrigger(this.triggerId);
        } else {
          this.loading = false;
        }
      },
      error: () => {
        this.loading = false;
        this.error = 'Failed to load categories and filters.';
      }
    });
  }

  private loadTrigger(id: string): void {
    this.triggerService.getById(id).subscribe({
      next: (trigger: TriggerDto) => {
        const frequency = this.getFrequencyFromCron(trigger.cronExpression);
        this.form.patchValue({
          name: trigger.name,
          frequency,
          categoryIds: trigger.categories.map(c => c.id),
          filterIds: trigger.filters.map(f => f.id)
        });
        this.loading = false;
      },
      error: () => {
        this.error = 'Failed to load trigger.';
        this.loading = false;
      }
    });
  }

  isCategorySelected(id: number): boolean {
    return (this.form.get('categoryIds')?.value as number[]).includes(id);
  }

  isFilterSelected(id: number): boolean {
    return (this.form.get('filterIds')?.value as number[]).includes(id);
  }

  toggleCategory(id: number): void {
    const current: number[] = [...this.form.get('categoryIds')?.value];
    const index = current.indexOf(id);
    if (index > -1) {
      current.splice(index, 1);
    } else {
      current.push(id);
    }
    this.form.patchValue({ categoryIds: current });
  }

  toggleFilter(id: number): void {
    const current: number[] = [...this.form.get('filterIds')?.value];
    const index = current.indexOf(id);
    if (index > -1) {
      current.splice(index, 1);
    } else {
      current.push(id);
    }
    this.form.patchValue({ filterIds: current });
  }

  onSubmit(): void {
    if (this.form.invalid) return;

    this.saving = true;
    this.error = '';

    const formValue = this.form.value;

    if (this.isEditMode && this.triggerId) {
      this.triggerService.update(this.triggerId, {
        ...formValue,
        isActive: true
      }).subscribe({
        next: () => this.router.navigate(['/dashboard']),
        error: (err) => {
          this.error = err.error?.message || 'Failed to update trigger.';
          this.saving = false;
        }
      });
    } else {
      this.triggerService.create(formValue).subscribe({
        next: () => this.router.navigate(['/dashboard']),
        error: (err) => {
          this.error = err.error?.message || 'Failed to create trigger.';
          this.saving = false;
        }
      });
    }
  }

  private getFrequencyFromCron(cron: string): TriggerFrequency {
    if (cron === '0 */6 * * *') return TriggerFrequency.Every6Hours;
    if (cron === '0 */12 * * *') return TriggerFrequency.Every12Hours;
    return TriggerFrequency.Daily;
  }
}
