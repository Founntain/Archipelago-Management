import { inject, Service } from '@angular/core';
import { environment } from '../../environemnts/environment';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ArchipelagoData } from './data/ArchipelagoData';

@Service()
export class Archipelago {
  baseUrl = environment.apiUrl + '/archipelago';

  private readonly http = inject(HttpClient);

  constructor() {}

  getArchipelago(): Observable<ArchipelagoData> {
    return this.http.get<ArchipelagoData>(`${this.baseUrl}`);
  }

  getArchipelagoPassword(archipelagoId: string): Observable<string> {
    return this.http.post<string>(`${this.baseUrl}/${archipelagoId}/password`, {},
    { withCredentials: true },);
  }

  toggleSignUpStatus(archipelagoId: string): Observable<string> {
    console.log(`${this.baseUrl}/${archipelagoId}/signup`);

    return this.http.post<string>(
      `${this.baseUrl}/${archipelagoId}/signup`,
      {},
      { withCredentials: true },
    );
  }
}
