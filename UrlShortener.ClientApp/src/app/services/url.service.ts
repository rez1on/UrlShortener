import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class UrlService {
  private apiUrl = 'api/url';

  constructor(private http: HttpClient) { }

  // DTO, які ми створили на бекенді
  getAllUrls(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  getUrlDetails(id: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }

  addUrl(longUrl: string): Observable<any> {
    return this.http.post<any>(this.apiUrl, { longUrl: longUrl });
  }

  deleteUrl(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }
}
