import { Injectable } from '@angular/core';
import { environment } from '../environments/environment.development';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable,tap } from 'rxjs';
import { jwtDecode } from 'jwt-decode';

@Injectable({
  providedIn: 'root'
})
export class AuthenticationService {

  private apiUrl = environment.apiUrl;
 
  private loggedIn = new BehaviorSubject<boolean>(!!localStorage.getItem('token'));
  public isLoggedIn = this.loggedIn.asObservable();

  constructor(private http: HttpClient) {}

  login(username: string, password: string): Observable<any> {
  return this.http.post(`https://localhost:7038/api/Account/login`, { username, password })
    .pipe(tap((res: any) => {
      localStorage.setItem('token', res.token);
      
      
      const decodedToken: any = jwtDecode(res.token);
      
      const userRole = decodedToken["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"];
      
      localStorage.setItem('role', userRole); 
      this.loggedIn.next(true);
    }));
}
  getRole(): string | null {
    return localStorage.getItem('role');
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('role');
    this.loggedIn.next(false);
  }
}
