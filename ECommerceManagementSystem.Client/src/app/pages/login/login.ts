import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  FormGroup,
  Validators,
  ReactiveFormsModule
} from '@angular/forms';
import { AuthService } from '../../services/auth';
import { TokenService } from '../../services/token';
import { Router } from '@angular/router';
@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  loginForm: FormGroup;

  constructor(
  private fb: FormBuilder,
  private authService: AuthService,
  private tokenService: TokenService,
  private router: Router
) {
  this.loginForm = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required]
  });
}

  onSubmit(): void {
  if (this.loginForm.invalid) {
    this.loginForm.markAllAsTouched();
    return;
  }

  this.authService.login(this.loginForm.value).subscribe({
    next: (response) => {
      this.tokenService.saveToken(response);

      alert(`Welcome ${response.name}! Your role is ${response.role}.`);

      if (response.role === 'Admin') {
        this.router.navigate(['/products']);
      } else {
        this.router.navigate(['/']);
      }
    },
    error: (error) => {
      alert(error.error?.message || 'Login failed. Please check your credentials.');
      console.error(error);
    }
  });
}
}