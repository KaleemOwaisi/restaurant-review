import { Component, OnInit, AfterViewInit, OnDestroy, ElementRef, ViewChild } from '@angular/core';
import { RestaurantService } from '../../core/services/restaurant.service';
import { CuisineService } from '../../core/services/cuisine.service';
import { RestaurantSummary } from '../../core/models/restaurant.model';
import { Cuisine } from '../../core/models/cuisine.model';

@Component({
  selector: 'app-restaurant-list',
  templateUrl: './restaurant-list.component.html',
  styleUrls: ['./restaurant-list.component.scss']
})
export class RestaurantListComponent implements OnInit, AfterViewInit, OnDestroy {
  @ViewChild('scrollAnchor') scrollAnchor!: ElementRef;

  restaurants: RestaurantSummary[] = [];
  cuisines: Cuisine[] = [];
  selectedCuisineId: number | null = null;

  page = 1;
  pageSize = 10;
  totalCount = 0;
  loading = false;
  initialLoading = true;

  private observer!: IntersectionObserver;

  constructor(
    private restaurantService: RestaurantService,
    private cuisineService: CuisineService
  ) {}

  ngOnInit(): void {
    this.cuisineService.getCuisines().subscribe(c => this.cuisines = c);
    this.loadRestaurants();
  }

  ngAfterViewInit(): void {
    this.observer = new IntersectionObserver(
      entries => {
        if (entries[0].isIntersecting && this.hasMore && !this.loading) {
          this.page++;
          this.loadRestaurants();
        }
      },
      { threshold: 0.1 }
    );
    this.observer.observe(this.scrollAnchor.nativeElement);
  }

  ngOnDestroy(): void {
    this.observer?.disconnect();
  }

  loadRestaurants(): void {
    this.loading = true;
    this.restaurantService
      .getRestaurants(this.page, this.pageSize, this.selectedCuisineId ?? undefined)
      .subscribe({
        next: (response) => {
          if (this.page === 1) {
            this.restaurants = response.items;
          } else {
            this.restaurants = [...this.restaurants, ...response.items];
          }
          this.totalCount = response.totalCount;
          this.loading = false;
          this.initialLoading = false;
        },
        error: () => {
          this.loading = false;
          this.initialLoading = false;
        }
      });
  }

  onCuisineChange(): void {
    this.page = 1;
    this.restaurants = [];
    this.initialLoading = true;
    this.loadRestaurants();
  }

  clearFilter(): void {
    this.selectedCuisineId = null;
    this.onCuisineChange();
  }

  get hasMore(): boolean {
    return this.restaurants.length < this.totalCount;
  }

  getStars(rating: number): number[] {
    return Array(5).fill(0).map((_, i) => i + 1);
  }

  getImageUrl(url: string): string {
    return url || 'https://placehold.co/600x400/e2e8f0/64748b?text=No+Image';
  }
}
