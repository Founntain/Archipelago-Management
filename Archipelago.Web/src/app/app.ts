import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Session } from './network/session';
import { Auth } from './network/auth';
import { CookieHelper } from './util/CookieHelper';

@Component({
  imports: [RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
})
export class App implements OnInit {
  private readonly session = inject(Session);
  private readonly authApi = inject(Auth);
  private readonly cookieHelper = inject(CookieHelper);

  ngOnInit(): void {
    let username = this.cookieHelper.getCookieByName('username');

    this.authApi.isUserAuthorized().subscribe({
      next: (result: any) => {
        if (result != null) {
          this.session.setUser(result);
        }
      },
      error: (e: any) => {
        this.session.setUser(null);
      },
    });
  }
}
