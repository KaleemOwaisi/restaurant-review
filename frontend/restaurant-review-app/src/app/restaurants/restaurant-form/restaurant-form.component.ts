import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { MessageService } from 'primeng/api';
import { RestaurantService } from '../../core/services/restaurant.service';
import { CuisineService } from '../../core/services/cuisine.service';
import { Cuisine } from '../../core/models/cuisine.model';

@Component({
  selector: 'app-restaurant-form',
  templateUrl: './restaurant-form.component.html',
  styleUrls: ['./restaurant-form.component.scss']
})
export class RestaurantFormComponent implements OnInit {
  form: FormGroup;
  cuisines: Cuisine[] = [];
  loading = false;
  submitting = false;
  isEditMode = false;
  restaurantId: number | null = null;

  constructor(
    private fb: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private restaurantService: RestaurantService,
    private cuisineService: CuisineService,
    private messageService: MessageService
  ) {
    this.form = this.fb.group({
      title: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(200)]],
      previewImageUrl: ['', [Validators.maxLength(2000)]],
      location: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(300)]],
      description: ['', [Validators.required, Validators.minLength(10), Validators.maxLength(2000)]],
      cuisineIds: [[]]
    });
  }

  ngOnInit(): void {
    this.cuisineService.getCuisines().subscribe(c => this.cuisines = c);

    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode = true;
      this.restaurantId = Number(id);
      this.loadRestaurant(this.restaurantId);
    }
  }

  private loadRestaurant(id: number): void {
    this.loading = true;
    this.restaurantService.getRestaurant(id).subscribe({
      next: (r) => {
        this.form.patchValue({
          title: r.title,
          previewImageUrl: r.previewImageUrl,
          location: r.location,
          description: r.description,
          cuisineIds: r.cuisines.map(c => c.id)
        });
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.router.navigate(['/restaurants']);
      }
    });
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting = true;
    const request = this.form.value;

    const operation = this.isEditMode
      ? this.restaurantService.updateRestaurant(this.restaurantId!, request)
      : this.restaurantService.createRestaurant(request);

    operation.subscribe({
      next: (r) => {
        this.messageService.add({
          severity: 'success',
          summary: this.isEditMode ? 'Restaurant updated!' : 'Restaurant created!',
          detail: r.title
        });
        this.router.navigate(['/restaurants', r.id]);
      },
      error: (err) => {
        const msg = err.error?.error || 'Operation failed. Please try again.';
        this.messageService.add({ severity: 'error', summary: 'Error', detail: msg });
        this.submitting = false;
      }
    });
  }

  get titleControl() { return this.form.get('title')!; }
  get locationControl() { return this.form.get('location')!; }
  get descriptionControl() { return this.form.get('description')!; }
}
