import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { roleGuard } from '../core/guards/role.guard';
import { RestaurantDetailComponent } from './restaurant-detail/restaurant-detail.component';
import { RestaurantFormComponent } from './restaurant-form/restaurant-form.component';
import { RestaurantsLandingComponent } from './restaurants-landing/restaurants-landing.component';

const routes: Routes = [
  {
    path: '',
    component: RestaurantsLandingComponent
  },
  {
    path: 'new',
    component: RestaurantFormComponent,
    canActivate: [roleGuard],
    data: { role: 'Owner' }
  },
  {
    path: ':id/edit',
    component: RestaurantFormComponent,
    canActivate: [roleGuard],
    data: { role: 'Owner' }
  },
  {
    path: ':id',
    component: RestaurantDetailComponent
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class RestaurantsRoutingModule {}
