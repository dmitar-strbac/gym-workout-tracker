import {
  HttpClient,
  HttpParams,
} from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { WorkoutQuery } from '../models/workout-query.model';
import { WorkoutRequest } from '../models/workout-request.model';
import { Workout } from '../models/workout.model';

const WORKOUTS_API_URL = '/api/workouts';

@Injectable({
  providedIn: 'root',
})
export class WorkoutService {
  private readonly http = inject(HttpClient);

  getAll(query: WorkoutQuery = {}): Observable<Workout[]> {
    let params = new HttpParams();

    if (query.type) {
      params = params.set('type', query.type);
    }

    if (query.from) {
      params = params.set('from', query.from);
    }

    if (query.to) {
      params = params.set('to', query.to);
    }

    return this.http.get<Workout[]>(
      WORKOUTS_API_URL,
      { params },
    );
  }

  getById(workoutId: string): Observable<Workout> {
    return this.http.get<Workout>(
      `${WORKOUTS_API_URL}/${workoutId}`,
    );
  }

  create(request: WorkoutRequest): Observable<Workout> {
    return this.http.post<Workout>(
      WORKOUTS_API_URL,
      request,
    );
  }

  update(
    workoutId: string,
    request: WorkoutRequest,
  ): Observable<Workout> {
    return this.http.put<Workout>(
      `${WORKOUTS_API_URL}/${workoutId}`,
      request,
    );
  }

  delete(workoutId: string): Observable<void> {
    return this.http.delete<void>(
      `${WORKOUTS_API_URL}/${workoutId}`,
    );
  }
}
