import {Injectable} from '@angular/core';
import {environment} from '../../environments/environment';
import {User} from '../shared/models/user';
import {HttpClient, HttpHeaders} from '@angular/common/http';
import {ReplaySubject} from 'rxjs';
import {map, catchError} from 'rxjs/operators';
import {Router} from '@angular/router';
import { BasketService } from '../basket/basket.service';
import { NotificationsService } from '../notifications/notifications.service';

@Injectable({
  providedIn: 'root'
})
export class AccountService {

  baseUrl = environment.apiUrl;
  private currentUserSource = new ReplaySubject<User | null>(1);
  currentUser$ = this.currentUserSource.asObservable();

  constructor(private http: HttpClient, private router: Router, private basketService: BasketService, private notificationsService: NotificationsService) {}

  login(model: any) {
    return this.http.post<User>(this.baseUrl + 'account/login', model).pipe(
      map((response: User) => {
        const user = response;
        if (user) {
          this.setCurrentUser(user);
          this.router.navigateByUrl('/shop');
        }
      }),
      catchError(error => {
        console.error('Login error', error);
        throw error;
      })
    );
  }

  register(model: any) {
    return this.http.post<User>(this.baseUrl + 'account/register', model).pipe(
      map(user => {
        if (user) {
          this.setCurrentUser(user);
          this.router.navigateByUrl('/shop');
        }
      }),
      catchError(error => {
        console.error('Register error', error);
        throw error;
      })
    );
  }

  logout() {
    localStorage.removeItem('user');
    this.currentUserSource.next(null);
    this.basketService.deleteLocalBasket();
    this.notificationsService.stopConnection();
    this.router.navigateByUrl('/shop');
  }

  confirmEmail(email: string, token: string) {
    return this.http.post<void>(this.baseUrl + 'account/confirm-email', {email, token});
  }

  resetPassword(email: string, token: string, newPassword: string) {
    return this.http.post<void>(this.baseUrl + 'account/reset-password', {email, token, newPassword});
  }

  /** Changes the signed-in user's password; the account is taken from the access token. */
  changePassword(currentPassword: string, newPassword: string) {
    return this.http.post<void>(this.baseUrl + 'account/change-password', {currentPassword, newPassword});
  }
  checkEmailExists(email: string) {
    const headers = new HttpHeaders().set('Authorization', `Bearer ${this.getTokenFromLocalStorage()}`);
    return this.http.get<boolean>(this.baseUrl + 'account/check-email-exists?email=' + email, { headers }).pipe(
      catchError(error => {
        console.error('Check email exists error', error);
        throw error;
      })
    );
  }

  checkUsernameExists(username: string) {
    return this.http.get<boolean>(this.baseUrl + 'account/check-username-exists?username=' + username).pipe(
      catchError(error => {
        console.error('Check username exists error', error);
        throw error;
      })
    );
  }


  loadCurrentUser(): void {
    const userString = localStorage.getItem('user');
    if (!userString) {
      this.currentUserSource.next(null);
      return;
    }
    const user: User = JSON.parse(userString);
    this.setCurrentUser(user);
  }
  setCurrentUser(user: User) {
    user.roles = [];
    const roles = this.getDecodedToken(user.token).role;
    Array.isArray(roles) ? user.roles = roles : user.roles.push(roles);
    localStorage.setItem('user', JSON.stringify(user));
    this.currentUserSource.next(user);

    this.notificationsService.startConnection(user.token);
  }

  getDecodedToken(token: string) {
    return JSON.parse(atob(token.split('.')[1]));
  }

  private getTokenFromLocalStorage() {
    const user = JSON.parse(localStorage.getItem('user') || '{}');
    return user.token;
  }
}
