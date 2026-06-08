import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Cuisine } from '../models/cuisine.model';

@Injectable({ providedIn: 'root' })
export class CuisineService {
  constructor(private http: HttpClient) {}

  getCuisines(): Observable<Cuisine[]> {
    return this.http.get<Cuisine[]>(`${environment.apiUrl}/cuisines`);
  }
}
