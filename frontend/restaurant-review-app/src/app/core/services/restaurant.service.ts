import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Restaurant, RestaurantCreateRequest, RestaurantSummary, RestaurantUpdateRequest } from '../models/restaurant.model';
import { PagedResponse } from '../models/paged-response.model';

@Injectable({ providedIn: 'root' })
export class RestaurantService {
  private readonly base = `${environment.apiUrl}/restaurants`;

  constructor(private http: HttpClient) {}

  getRestaurants(page: number, pageSize: number, cuisineId?: number): Observable<PagedResponse<RestaurantSummary>> {
    let params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);
    if (cuisineId) {
      params = params.set('cuisineId', cuisineId);
    }
    return this.http.get<PagedResponse<RestaurantSummary>>(this.base, { params });
  }

  getRestaurant(id: number): Observable<Restaurant> {
    return this.http.get<Restaurant>(`${this.base}/${id}`);
  }

  createRestaurant(request: RestaurantCreateRequest): Observable<Restaurant> {
    return this.http.post<Restaurant>(this.base, request);
  }

  updateRestaurant(id: number, request: RestaurantUpdateRequest): Observable<Restaurant> {
    return this.http.put<Restaurant>(`${this.base}/${id}`, request);
  }

  deleteRestaurant(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
