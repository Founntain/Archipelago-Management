import { Service } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { UserData } from './data/UserData';

@Service()
export class Session {
  private readonly _user$ = new BehaviorSubject<UserData | null>(null);

  readonly user$ = this._user$.asObservable();

  setUser(user: UserData | null) {
    this._user$.next(user);
  }

  get snapshotUser(): UserData | null {
    return this._user$.value;
  }
}
