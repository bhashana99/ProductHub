import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-user-login',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './user-login.component.html',
  styleUrl: './user-login.component.css',
})
export class UserLoginComponent {
  loginForm: FormGroup;
  error = '';
  message = '';

  constructor(private fb: FormBuilder, private authService: AuthService, private router: Router) {
    this.loginForm = this.fb.group({
      username: ['', [Validators.required, Validators.minLength(6)]],
      password: ['', [Validators.required, Validators.minLength(6)]],
    });
  }

  get username() {
    return this.loginForm.get('username');
  }

  get password() {
    return this.loginForm.get('password');
  }

  login() {
    this.error = '';
    this.message = '';

    if (this.loginForm.invalid) {
      this.error = 'Please fill the form correctly!';
      return;
    }

    const user = this.loginForm.value;

    this.authService.userLogin(user).subscribe({
      next: (res: any) => {
        this.message = res.Message || res.message;
        console.log('User:', res.user);
        console.log('JWT Token:', res.token);

        localStorage.setItem('token', res.token);
        this.router.navigate(['/create']);
      },
      error: (err) => {
        if (err.error && err.error.Message) {
          this.error = err.error.Message;
        } else if (typeof err.error === 'string') {
          this.error = err.error;
        } else {
          this.error = 'Login failed';
        }
      },
    });
  }
}
