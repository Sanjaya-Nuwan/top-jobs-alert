import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { TriggerDto, CreateTriggerRequest, UpdateTriggerRequest } from '../models';

@Injectable({ providedIn: 'root' })
export class TriggerService {
  private readonly baseUrl = `${environment.apiUrl}/triggers`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<TriggerDto[]> {
    return this.http.get<TriggerDto[]>(this.baseUrl);
  }

  getById(id: string): Observable<TriggerDto> {
    return this.http.get<TriggerDto>(`${this.baseUrl}/${id}`);
  }

  create(request: CreateTriggerRequest): Observable<TriggerDto> {
    return this.http.post<TriggerDto>(this.baseUrl, request);
  }

  update(id: string, request: UpdateTriggerRequest): Observable<TriggerDto> {
    return this.http.put<TriggerDto>(`${this.baseUrl}/${id}`, request);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  toggle(id: string): Observable<{ isActive: boolean }> {
    return this.http.patch<{ isActive: boolean }>(`${this.baseUrl}/${id}/toggle`, {});
  }
}
