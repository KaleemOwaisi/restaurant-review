import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { RestaurantService } from '../../core/services/restaurant.service';
import { ReviewService } from '../../core/services/review.service';
import { AuthService } from '../../core/services/auth.service';
import { Restaurant } from '../../core/models/restaurant.model';
import { Review } from '../../core/models/review.model';

@Component({
  selector: 'app-restaurant-detail',
  templateUrl: './restaurant-detail.component.html',
  styleUrls: ['./restaurant-detail.component.scss']
})
export class RestaurantDetailComponent implements OnInit {
  restaurant: Restaurant | null = null;
  loading = true;
  reviewForm: FormGroup;
  submittingReview = false;
  showReviewForm = false;
  userHasReviewed = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private fb: FormBuilder,
    private restaurantService: RestaurantService,
    private reviewService: ReviewService,
    public auth: AuthService,
    private messageService: MessageService
  ) {
    this.reviewForm = this.fb.group({
      rating: [null, [Validators.required, Validators.min(1), Validators.max(5)]],
      comment: ['', [Validators.required, Validators.minLength(10), Validators.maxLength(1000)]]
    });
  }

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id) {
      this.router.navigate(['/restaurants']);
      return;
    }
    this.loadRestaurant(id);
  }

  loadRestaurant(id: number): void {
    this.loading = true;
    this.restaurantService.getRestaurant(id).subscribe({
      next: (r) => {
        this.restaurant = r;
        this.loading = false;
        this.checkUserReview();
      },
      error: () => {
        this.loading = false;
        this.router.navigate(['/restaurants']);
      }
    });
  }

  private checkUserReview(): void {
    const userId = this.auth.currentUser?.userId;
    this.userHasReviewed = this.restaurant?.reviews.some(r => r.reviewerId === userId) ?? false;
  }

  submitReview(): void {
    if (this.reviewForm.invalid) {
      this.reviewForm.markAllAsTouched();
      return;
    }

    this.submittingReview = true;
    this.reviewService.createReview(this.restaurant!.id, this.reviewForm.value).subscribe({
      next: (review) => {
        this.restaurant!.reviews.unshift(review);
        this.userHasReviewed = true;
        this.showReviewForm = false;
        this.reviewForm.reset();
        this.submittingReview = false;
        this.messageService.add({ severity: 'success', summary: 'Review submitted!', detail: 'Thank you for your review.' });
      },
      error: (err) => {
        const msg = err.error?.error || 'Failed to submit review.';
        this.messageService.add({ severity: 'error', summary: 'Error', detail: msg });
        this.submittingReview = false;
      }
    });
  }

  deleteReview(review: Review): void {
    this.reviewService.deleteReview(review.id).subscribe({
      next: () => {
        this.restaurant!.reviews = this.restaurant!.reviews.filter(r => r.id !== review.id);
        this.userHasReviewed = false;
        this.messageService.add({ severity: 'info', summary: 'Review deleted' });
      },
      error: () => {
        this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Could not delete review.' });
      }
    });
  }

  getAverageRating(): number {
    if (!this.restaurant?.reviews.length) return 0;
    const sum = this.restaurant.reviews.reduce((acc, r) => acc + r.rating, 0);
    return Math.round((sum / this.restaurant.reviews.length) * 10) / 10;
  }

  getStars(rating: number): number[] {
    return Array(5).fill(0).map((_, i) => i + 1);
  }

  getImageUrl(url: string): string {
    return url || 'https://placehold.co/1200x400/e2e8f0/64748b?text=No+Image';
  }

  get isOwnRestaurant(): boolean {
    return this.auth.isOwner && this.restaurant?.ownerId === this.auth.currentUser?.userId;
  }
}
