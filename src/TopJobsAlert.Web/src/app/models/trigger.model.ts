export interface TriggerDto {
  id: string;
  name: string;
  cronExpression: string;
  isActive: boolean;
  lastRunAt: string | null;
  nextRunAt: string | null;
  categories: CategoryDto[];
  filters: FilterDto[];
}

export interface CreateTriggerRequest {
  name: string;
  categoryIds: number[];
  filterIds: number[];
  frequency: TriggerFrequency;
}

export interface UpdateTriggerRequest {
  name: string;
  categoryIds: number[];
  filterIds: number[];
  frequency: TriggerFrequency;
  isActive: boolean;
}

export interface CategoryDto {
  id: number;
  name: string;
  slug: string;
}

export interface FilterDto {
  id: number;
  name: string;
  slug: string;
}

export interface ScrapedJobDto {
  id: string;
  jobTitle: string;
  company: string;
  jobUrl: string;
  closingDate: string | null;
  scrapedAt: string;
  emailSent: boolean;
}

export enum TriggerFrequency {
  Every6Hours = 'Every6Hours',
  Every12Hours = 'Every12Hours',
  Daily = 'Daily'
}
