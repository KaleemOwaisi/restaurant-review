export interface Review {
  id: number;
  restaurantId: number;
  reviewerId: string;
  reviewerName: string;
  rating: number;
  comment: string;
  createdAt: string;
}

export interface ReviewCreateRequest {
  rating: number;
  comment: string;
}
