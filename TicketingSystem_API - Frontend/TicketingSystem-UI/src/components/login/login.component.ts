import { Component } from '@angular/core';
import { Login } from '../../models/ticket';
import { FormsModule, NgForm } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthenticationService } from '../../services/authentication.service';
import { NgIf } from '@angular/common';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule,NgIf],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  loging: Login = {username: "", password: ""};
  errorMessage: string = "";
  constructor(private authService: AuthenticationService, private router: Router) {}

  onSubmit(form: NgForm) {
    if (form.invalid) return;

    this.authService.login(this.loging.username, this.loging.password).subscribe({
      next: (res) => {
          
        localStorage.setItem('token' , res.token);
        this.router.navigate(['/dashboard']);
      },
      error: (err) => {
          
        console.log(err); 
        this.errorMessage = err.error.message || 'Login failed. Please try again.';
      }
    });
  }
}
