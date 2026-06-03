import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private baseUrl = environment.apiUrl;
  constructor(private http: HttpClient) { }

  // --- Monitored URLs ---
  // getUrls(): Observable<any[]> {
  //   return this.http.get<any[]>(`${this.baseUrl}/api/urls`);
  // }
  //
  // addUrl(payload: { name: string; url: string }): Observable<any> {
  //   return this.http.post(`${this.baseUrl}/api/urls`, payload);
  // }
  //
  // deleteUrl(id: number): Observable<any> {
  //   return this.http.delete(`${this.baseUrl}/api/urls/${id}`);
  // }
  //
  // // --- Dashboard ---
  // getDashboard(): Observable<any[]> {
  //   return this.http.get<any[]>(`${this.baseUrl}/api/dashboard`);
  // }
  //
  // // --- History ---
  // getUrlHistory(id: number): Observable<any[]> {
  //   return this.http.get<any[]>(`${this.baseUrl}/api/urls/${id}/history`);
  // }
}
