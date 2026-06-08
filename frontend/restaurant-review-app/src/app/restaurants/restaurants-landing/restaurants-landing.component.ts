import { Component } from '@angular/core';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-restaurants-landing',
  template: `
    <app-restaurant-list *ngIf="auth.isReviewer"></app-restaurant-list>
    <app-owner-dashboard *ngIf="auth.isOwner"></app-owner-dashboard>
  `
})
export class RestaurantsLandingComponent {
  constructor(public auth: AuthService) {}
}
