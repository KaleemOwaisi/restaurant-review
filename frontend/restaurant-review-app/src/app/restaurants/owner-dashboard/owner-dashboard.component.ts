import { Component, OnInit } from '@angular/core';
import { ConfirmationService, MessageService } from 'primeng/api';
import { RestaurantService } from '../../core/services/restaurant.service';
import { RestaurantSummary } from '../../core/models/restaurant.model';

@Component({
  selector: 'app-owner-dashboard',
  templateUrl: './owner-dashboard.component.html',
  styleUrls: ['./owner-dashboard.component.scss']
})
export class OwnerDashboardComponent implements OnInit {
  restaurants: RestaurantSummary[] = [];
  loading = true;
  deleting: number | null = null;

  constructor(
    private restaurantService: RestaurantService,
    private confirmationService: ConfirmationService,
    private messageService: MessageService
  ) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.restaurantService.getRestaurants(1, 50).subscribe({
      next: (r) => {
        this.restaurants = r.items;
        this.loading = false;
      },
      error: () => { this.loading = false; }
    });
  }

  confirmDelete(restaurant: RestaurantSummary): void {
    this.confirmationService.confirm({
      message: `Are you sure you want to delete "${restaurant.title}"? This action cannot be undone.`,
      header: 'Delete Restaurant',
      icon: 'pi pi-exclamation-triangle',
      acceptButtonStyleClass: 'p-button-danger',
      accept: () => this.delete(restaurant)
    });
  }

  private delete(restaurant: RestaurantSummary): void {
    this.deleting = restaurant.id;
    this.restaurantService.deleteRestaurant(restaurant.id).subscribe({
      next: () => {
        this.restaurants = this.restaurants.filter(r => r.id !== restaurant.id);
        this.deleting = null;
        this.messageService.add({ severity: 'success', summary: 'Deleted', detail: `"${restaurant.title}" has been removed.` });
      },
      error: () => {
        this.deleting = null;
        this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Could not delete restaurant.' });
      }
    });
  }

  getStars(rating: number): number[] {
    return Array(5).fill(0).map((_, i) => i + 1);
  }

  getImageUrl(url: string): string {
    return url || 'https://placehold.co/600x400/e2e8f0/64748b?text=No+Image';
  }
}
