import { inject, Service } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ArchipelagoData } from './data/ArchipelagoData';
import { environment } from '../../environments/environment';

@Service()
export class Archipelago {
  baseUrl = environment.apiUrl + '/archipelago';

  private readonly http = inject(HttpClient);

  constructor() {}

  getArchipelago(): Observable<ArchipelagoData> {
    return this.http.get<ArchipelagoData>(`${this.baseUrl}`);
  }

  getArchipelagoPassword(archipelagoId: string): Observable<string> {
    return this.http.post<string>(
      `${this.baseUrl}/${archipelagoId}/password`,
      {},
      { withCredentials: true },
    );
  }

  toggleSignUpStatus(archipelagoId: string): Observable<string> {
    return this.http.post<string>(
      `${this.baseUrl}/${archipelagoId}/signup`,
      {},
      { withCredentials: true },
    );
  }

  updateParticipantInfo(archipelagoId: string, games: string, worlds: string) {
    console.log('REQUYEST');
    console.log(archipelagoId, games, worlds);

    return this.http.post<string>(
      `${this.baseUrl}/${archipelagoId}/updateParticipant`,
      {
        games: games,
        worlds: worlds,
      },
      { withCredentials: true },
    );
  }

  updateAllSupporterStatus() {
    return this.http.post<string>(
      `${this.baseUrl}/updateAllSupporterStatus`, {}, { withCredentials: true },
    );
  }
}
