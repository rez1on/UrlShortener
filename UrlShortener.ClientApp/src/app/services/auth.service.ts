import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject } from 'rxjs';
import { tap } from 'rxjs/operators';
import { jwtDecode } from 'jwt-decode';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'api/account';
  private tokenKey = 'authToken';
  private authState = new BehaviorSubject<boolean>(this.isTokenValid());
  public isLoggedIn$ = this.authState.asObservable();

  constructor(private http: HttpClient) { }

  login(loginDto: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/login`, loginDto).pipe(
      tap(response => {
        this.saveToken(response.token);
        this.authState.next(true);
      })
    );
  }

  logout(): void {
    localStorage.removeItem(this.tokenKey);
    this.authState.next(false);
  }

  saveToken(token: string): void {
    localStorage.setItem(this.tokenKey, token);
  }

  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  private isTokenValid(): boolean {
    const token = this.getToken();
    if (!token) return false;

    try {
      const decoded: any = jwtDecode(token);
      const isExpired = decoded.exp * 1000 < Date.now();
      return !isExpired;
    } catch (error) {
      return false;
    }
  }

  private getDecodedToken(): any | null {
    const token = this.getToken();
    if (!token) return null;
    try {
      return jwtDecode(token);
    } catch (error) {
      return null;
    }
  }

  getUserId(): string | null {
    const token = this.getDecodedToken();
    return token ? token['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'] : null;
  }

  isAdmin(): boolean {
    const token = this.getDecodedToken();
    const roles = token ? token['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/role'] : null;
    if (!roles) return false;
    if (Array.isArray(roles)) {
      return roles.includes('Admin');
    }
    return roles === 'Admin';
  }
}
