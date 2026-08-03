import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { MonthlyProgress } from '../models/monthly-progress.model';

const MONTHLY_PROGRESS_API_URL = '/api/progress/monthly';

@Injectable({
  providedIn: 'root',
})
export class ProgressService {
  private readonly http = inject(HttpClient);

  getMonthly(year: number, month: number): Observable<MonthlyProgress> {
    const params = new HttpParams().set('year', year).set('month', month);

    return this.http.get<MonthlyProgress>(MONTHLY_PROGRESS_API_URL, { params });
  }
}
