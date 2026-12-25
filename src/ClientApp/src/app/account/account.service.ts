import {Injectable, computed, inject, signal} from '@angular/core';
import {toObservable} from '@angular/core/rxjs-interop';
import {HttpClient, HttpParams} from '@angular/common/http';
import {Router} from '@angular/router';
import {Observable, map, tap} from 'rxjs';
import {environment} from '../../environments/environment';
import {User} from '../shared/models/user';
import {BasketService} from '../basket/basket.service';
import {ToastService} from '../core/services/toast.service';
import {NotificationsService} from '../notifications/notifications.service';

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  firstName: string;
  lastName: string;
  gender: string;
  dateOfBirth: string;
  email: string;
  password: string;
}

interface JwtPayload {
  exp?: number;
  role?: string | string[];
}

const USER_STORAGE_KEY = 'user';

@Injectable({providedIn: 'root'})
export class AccountService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly basketService = inject(BasketService);
  private readonly notificationsService = inject(NotificationsService);
  private readonly toast = inject(ToastService);
  private readonly baseUrl = environment.apiUrl;

  // Restored synchronously, so route guards already know the user on a page refresh.
  private readonly currentUserState = signal<User | null>(this.restoreUser());

  readonly currentUser = this.currentUserState.asReadonly();
  readonly isAuthenticated = computed(() => this.currentUser() !== null);
  readonly isAdmin = computed(() => this.currentUser()?.roles.includes('Administrator') ?? false);
  /** Observable view of {@link currentUser} for templates and code that still use the async pipe. */
  readonly currentUser$ = toObservable(this.currentUser);

  login(credentials: LoginRequest): Observable<User> {
    return this.http.post<User>(this.baseUrl + 'account/login', credentials).pipe(
      tap(user => this.signIn(user))
    );
  }

  register(request: RegisterRequest): Observable<User> {
    return this.http.post<User>(this.baseUrl + 'account/register', request).pipe(
      tap(user => this.signIn(user))
    );
  }

  logout(): void {
    // Sent while the token is still known: the dashboard cookie must not outlive the administrator's session.
    if (this.isAdmin()) {
      this.http.delete(this.baseUrl + 'admin/jobs-session', {withCredentials: true}).subscribe({error: () => undefined});
    }
    localStorage.removeItem(USER_STORAGE_KEY);
    this.currentUserState.set(null);
    this.basketService.deleteLocalBasket();
    this.notificationsService.stopConnection();
    void this.router.navigateByUrl('/shop');
  }

  /** For actions that need an account: sends a visitor to the sign-in page and back here afterwards. */
  ensureSignedIn(reason: string): boolean {
    if (this.isAuthenticated()) return true;

    this.toast.info(reason);
    void this.router.navigate(['/account/login'], {queryParams: {returnUrl: this.router.url}});
    return false;
  }

  /** Opens the real-time connection for a user restored from storage. */
  connectRealtime(): void {
    const user = this.currentUser();
    if (user) this.notificationsService.startConnection(user.token);
  }

  confirmEmail(email: string, token: string): Observable<void> {
    return this.http.post<void>(this.baseUrl + 'account/confirm-email', {email, token});
  }

  resetPassword(email: string, token: string, newPassword: string): Observable<void> {
    return this.http.post<void>(this.baseUrl + 'account/reset-password', {email, token, newPassword});
  }

  /** Changes the signed-in user's password; the account is taken from the access token. */
  changePassword(currentPassword: string, newPassword: string): Observable<void> {
    return this.http.post<void>(this.baseUrl + 'account/change-password', {currentPassword, newPassword});
  }

  checkEmailExists(email: string): Observable<boolean> {
    return this.http.get<boolean>(this.baseUrl + 'account/check-email-exists', {params: new HttpParams().set('email', email)});
  }

  checkUsernameExists(userName: string): Observable<boolean> {
    return this.http.get<boolean>(this.baseUrl + 'account/check-username-exists', {params: new HttpParams().set('userName', userName)});
  }

  /** Re-reads the profile (e.g. after a photo change) while keeping the session token. */
  refreshCurrentUser(): Observable<User> {
    return this.http.get<User>(this.baseUrl + 'account').pipe(
      map(user => this.withRoles(user)),
      tap(user => this.store(user))
    );
  }

  private signIn(user: User): void {
    const signedIn = this.withRoles(user);
    this.store(signedIn);
    this.notificationsService.startConnection(signedIn.token);
  }

  private store(user: User): void {
    localStorage.setItem(USER_STORAGE_KEY, JSON.stringify(user));
    this.currentUserState.set(user);
  }

  private restoreUser(): User | null {
    const stored = localStorage.getItem(USER_STORAGE_KEY);
    if (!stored) return null;

    try {
      const user = JSON.parse(stored) as User;
      const payload = decodeToken(user.token);
      // An expired token would only produce 401s; start signed out instead.
      if (payload.exp && payload.exp * 1000 <= Date.now()) {
        localStorage.removeItem(USER_STORAGE_KEY);
        return null;
      }
      return this.withRoles(user);
    } catch {
      localStorage.removeItem(USER_STORAGE_KEY);
      return null;
    }
  }

  private withRoles(user: User): User {
    const role = decodeToken(user.token).role;
    return {...user, roles: role === undefined ? [] : Array.isArray(role) ? role : [role]};
  }
}

function decodeToken(token: string): JwtPayload {
  const payload = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
  return JSON.parse(atob(payload)) as JwtPayload;
}
