import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.scss']
})
export class RegisterComponent {
  form: FormGroup;
  loading = false;
  errorMessage = '';

  roleOptions = [
    { label: 'Reviewer', value: 0, icon: 'pi pi-star' },
    { label: 'Restaurant Owner', value: 1, icon: 'pi pi-home' }
  ];

  constructor(private fb: FormBuilder, private auth: AuthService, private router: Router) {
    this.form = this.fb.group({
      firstName: ['', [Validators.required, Validators.minLength(1)]],
      lastName: ['', [Validators.required, Validators.minLength(1)]],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      role: [0, Validators.required]
    });

    if (auth.isAuthenticated) {
      router.navigate(['/restaurants']);
    }
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading = true;
    this.errorMessage = '';

    this.auth.register(this.form.value).subscribe({
      next: () => this.router.navigate(['/restaurants']),
      error: (err) => {
        if (err.error?.errors) {
          this.errorMessage = err.error.errors.join(' ');
        } else {
          this.errorMessage = err.error?.error || 'Registration failed. Please try again.';
        }
        this.loading = false;
      }
    });
  }

  get firstNameControl() { return this.form.get('firstName')!; }
  get lastNameControl() { return this.form.get('lastName')!; }
  get emailControl() { return this.form.get('email')!; }
  get passwordControl() { return this.form.get('password')!; }
}
