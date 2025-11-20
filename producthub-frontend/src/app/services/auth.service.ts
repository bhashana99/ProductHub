import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { User } from '../models/user.model';
import { Observable } from 'rxjs';
import { AuthResponse } from '../models/authResponse';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  
  private apiUrl = "https://localhost:7044/api/auth";

  constructor(private http:HttpClient){}

  userRegister(user:User): Observable<any>{
    return this.http.post(`${this.apiUrl}/register`,user);
  }

  userLogin(user:User): Observable<any>{
    return this.http.post(`${this.apiUrl}/login`,user);
  }
}
