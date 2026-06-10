import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { CategoryDto, FilterDto } from '../models';

@Injectable({ providedIn: 'root' })
export class CategoryService {
  constructor(private http: HttpClient) {}

  getCategories(): Observable<CategoryDto[]> {
    return this.http.get<CategoryDto[]>(`${environment.apiUrl}/categories`);
  }

  getFilters(): Observable<FilterDto[]> {
    return this.http.get<FilterDto[]>(`${environment.apiUrl}/filters`);
  }
}
