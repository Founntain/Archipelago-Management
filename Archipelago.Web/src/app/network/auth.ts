import { inject, Service } from '@angular/core';
import { environment } from '../../environemnts/environment';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { UserData } from './data/UserData';

@Service()
export class Auth {
  baseUrl = environment.apiUrl + '/auth';

  private readonly http = inject(HttpClient);

  constructor() {}

  isUserAuthorized(): Observable<UserData> {
    return this.http.post<UserData>(`${this.baseUrl}`, {}, { withCredentials: true });
  }

  logout(): Observable<UserData> {
    return this.http.post<UserData>(`${this.baseUrl}/logout`, {}, { withCredentials: true });
  }
}
