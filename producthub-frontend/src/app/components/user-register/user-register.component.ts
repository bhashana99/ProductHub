import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-user-register',
  imports: [CommonModule,ReactiveFormsModule],
  templateUrl: './user-register.component.html',
  styleUrl: './user-register.component.css',
})
export class UserRegisterComponent {
  registerForm: FormGroup;
  error = '';
  message = '';

  constructor(private fb: FormBuilder, private authService: AuthService) {
    this.registerForm = this.fb.group({
      username: ['', [Validators.required, Validators.minLength(6)]],
      password: ['', [Validators.required, Validators.minLength(6)]],
       confirmPassword: ['', [Validators.required]],
    },
    {validators : this.passwordMatchValidator}
  );
  }

   passwordMatchValidator(group: AbstractControl) {
    const password = group.get('password')?.value;
    const confirm = group.get('confirmPassword')?.value;
    return password === confirm ? null : { mismatch: true };
  }

  get username() {
    return this.registerForm.get('username');
  }

  get password() {
    return this.registerForm.get('password');
  }

  get confirmPassword() {
    return this.registerForm.get('confirmPassword');
  }

  registerUser() {
    this.message = '';
    this.error = '';

    if (this.registerForm.invalid) {
      this.error = 'Please fill the form correctly!';
      return;
    }

    this.authService.userRegister(this.registerForm.value).subscribe({
      next: (res)=>{
        this.message = "User registered successfully!";
        console.log("response "+ JSON.stringify(res));
        this.registerForm.reset();
      },
      error : (err) => {
        this.error = 'Error register : ' + err.message;
      }
    })
  }
}
