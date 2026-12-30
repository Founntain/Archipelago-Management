import { Component, computed, inject, signal } from '@angular/core';
import { Session } from '../../network/session';
import { map, Observable } from 'rxjs';
import { UserData } from '../../network/data/UserData';
import { AsyncPipe, DatePipe } from '@angular/common';
import { Archipelago } from '../../network/archipelago';
import { rxResource } from '@angular/core/rxjs-interop';
import { ArchipelagoData } from '../../network/data/ArchipelagoData';
import { Auth } from '../../network/auth';
import { environment } from '../../../environments/environment';
import { MatExpansionPanel, MatExpansionPanelHeader, MatExpansionPanelTitle } from '@angular/material/expansion';

@Component({
  imports: [AsyncPipe, DatePipe, MatExpansionPanel, MatExpansionPanelHeader],
  selector: 'app-home',
  styleUrl: './home.scss',
  templateUrl: './home.html',
})
export class Home {
  private readonly session = inject(Session);
  private readonly auth = inject(Auth);
  private readonly archipelago = inject(Archipelago);

  protected user$: Observable<UserData | null>;

  protected userGames = signal<string>('');
  protected userWorlds = signal<string>('');

  protected interestEndDate = computed(() => {
    const ap = this.currentArchipelago.value();

    if (!ap) return new Date(-8640000000000000);

    return new Date(ap.interestCheckEnd);
  });

  protected startDate = computed(() => {
    const ap = this.currentArchipelago.value();

    if (!ap) return new Date(-8640000000000000);

    return new Date(ap.startDate);
  });

  protected currentDate = computed(() => new Date());

  protected isPreparing = computed(() => this.interestEndDate() < this.currentDate() && this.startDate() > this.currentDate(),);

  protected currentArchipelago = rxResource({
    stream: () => this.archipelago.getArchipelago().pipe(map((res) => res as ArchipelagoData)),
  });

  private t = computed(() => {
    console.log(this.userGames(), this.userWorlds());
  });

  protected archipelagoPassword = rxResource({
    params: () => {
      const currentArchipelago = this.currentArchipelago.value();

      if (!currentArchipelago?.isStarted) {
        return undefined;
      }

      return currentArchipelago.id;
    },
    stream: ({ params }) => {
      if (!params) {
        throw new Error('ArchipelagoId is required');
      }

      return this.archipelago.getArchipelagoPassword(params).pipe(map((res) => res as string));
    },
  });

  protected participants = computed(() => {
    return this.currentArchipelago.value()?.participants ?? [];
  });

  protected isSignedUp = computed(() => {
    let username = this.session.snapshotUser?.username;

    let participants = this.participants();
    return participants.some((participant) => participant.username === username);
  });

  constructor() {
    this.user$ = this.session.user$;
  }

  protected loginClick() {
    const { protocol, hostname, port } = window.location;
    const baseUrl = `${protocol}//${hostname}${port ? `:${port}` : ''}`;

    let url = `https://discord.com/oauth2/authorize?client_id=1582413174076870748&response_type=code&redirect_uri=${encodeURIComponent(environment.apiUrl + '/auth/discord')}&scope=identify&state=${encodeURIComponent(baseUrl)}`;

    window.location.assign(url);
  }

  protected toggleSignStatus() {
    let archipelagoId = this.currentArchipelago.value()?.id;

    console.log(archipelagoId);

    if (!archipelagoId) return;

    this.archipelago.toggleSignUpStatus(archipelagoId).subscribe({
      complete: () => {
        this.currentArchipelago.reload();
      },
    });
  }

  protected logout() {
    this.auth.logout().subscribe({
      complete: () => {
        this.session.setUser(null);
      },
    });
  }

  protected submitChanges() {
    let archipelagoId = this.currentArchipelago.value()?.id;
    let games = this.userGames();
    let worlds = this.userWorlds();

    if (!archipelagoId || !games || !worlds) return;

    this.archipelago.updateParticipantInfo(archipelagoId, games, worlds).subscribe({
      complete: () => {
        this.currentArchipelago.reload();
      },
    });
  }

  protected updateSupporterStatus() {
    this.archipelago.updateAllSupporterStatus().subscribe({
      complete: () => {
        this.currentArchipelago.reload();
      },
    });
  }

  protected readonly DatePipe = DatePipe;
}
