import { HttpClient } from '@angular/common/http';
import { DOCUMENT, Injectable, inject } from '@angular/core';
import { Observable, map, tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { User } from '../shared/models/user';

@Injectable({
  providedIn: 'root'
})
export class AdminService {
  private http = inject(HttpClient);
  private document = inject(DOCUMENT);

  baseUrl = environment.apiUrl;

  /**
   * Opens the Hangfire dashboard. A page navigation cannot send the access token, so the API first
   * exchanges it for a short-lived cookie; `withCredentials` lets the browser keep that cookie.
   */
  openJobsDashboard(): Observable<void> {
    return this.http.post(this.baseUrl + 'admin/jobs-session', null, {withCredentials: true}).pipe(
      tap(() => this.document.location.assign(environment.jobsUrl)),
      map(() => undefined)
    );
  }

  getUsersWithRoles() {
    return this.http.get<User[]>(this.baseUrl + 'admin/users-with-roles');
  }

  updateUserRoles(username: string, roles: string[]) {
    return this.http.post<string[]>(this.baseUrl + 'admin/edit-roles/'
      + username + '?roles=' + roles, {});
  }

  getRoles() {
    return this.http.get<string[]>(this.baseUrl + 'admin/roles');
  }

  addRole(roleName: string) {
    return this.http.post(this.baseUrl + 'admin/add-role', { roleName });
  }

  deleteRole(roleName: string) {
    return this.http.delete(this.baseUrl + 'admin/delete-role/' + roleName);
  }
}
