import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { MenuItem } from 'primeng/api';
import { AuthService } from '../../../core/services/auth.service';
import { CurrentUser } from '../../../core/models/user.model';

@Component({
  selector: 'app-navbar',
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.scss']
})
export class NavbarComponent implements OnInit {
  menuItems: MenuItem[] = [];
  userMenuItems: MenuItem[] = [];
  currentUser: CurrentUser | null = null;

  constructor(public auth: AuthService, private router: Router) {}

  ngOnInit(): void {
    this.auth.currentUser$.subscribe(user => {
      this.currentUser = user;
      this.buildMenu(user);
    });
  }

  private buildMenu(user: CurrentUser | null): void {
    if (!user) {
      this.menuItems = [];
      this.userMenuItems = [];
      return;
    }

    this.menuItems = [
      {
        label: user.role === 'Owner' ? 'My Restaurants' : 'Restaurants',
        icon: 'pi pi-list',
        routerLink: '/restaurants'
      }
    ];

    if (user.role === 'Owner') {
      this.menuItems.push({
        label: 'Add Restaurant',
        icon: 'pi pi-plus',
        routerLink: '/restaurants/new'
      });
    }

    this.userMenuItems = [
      {
        label: `${user.firstName} ${user.lastName}`,
        items: [
          {
            label: 'Sign Out',
            icon: 'pi pi-sign-out',
            command: () => this.auth.logout()
          }
        ]
      }
    ];
  }

  get userInitials(): string {
    if (!this.currentUser) return '';
    return `${this.currentUser.firstName[0]}${this.currentUser.lastName[0]}`.toUpperCase();
  }
}
