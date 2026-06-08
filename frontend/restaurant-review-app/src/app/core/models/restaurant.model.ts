import { Cuisine } from './cuisine.model';
import { Review } from './review.model';

export interface RestaurantSummary {
  id: number;
  title: string;
  previewImageUrl: string;
  location: string;
  description: string;
  averageRating: number;
  reviewCount: number;
  cuisines: Cuisine[];
  createdAt: string;
}

export interface Restaurant extends RestaurantSummary {
  ownerId: string;
  ownerName: string;
  reviews: Review[];
  updatedAt: string;
}

export interface RestaurantCreateRequest {
  title: string;
  previewImageUrl: string;
  location: string;
  description: string;
  cuisineIds: number[];
}

export interface RestaurantUpdateRequest extends RestaurantCreateRequest {}
