import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Review, ReviewCreateRequest } from '../models/review.model';

@Injectable({ providedIn: 'root' })
export class ReviewService {
  constructor(private http: HttpClient) {}

  getReviews(restaurantId: number): Observable<Review[]> {
    return this.http.get<Review[]>(`${environment.apiUrl}/restaurants/${restaurantId}/reviews`);
  }

  createReview(restaurantId: number, request: ReviewCreateRequest): Observable<Review> {
    return this.http.post<Review>(`${environment.apiUrl}/restaurants/${restaurantId}/reviews`, request);
  }

  deleteReview(id: number): Observable<void> {
    return this.http.delete<void>(`${environment.apiUrl}/reviews/${id}`);
  }
}
