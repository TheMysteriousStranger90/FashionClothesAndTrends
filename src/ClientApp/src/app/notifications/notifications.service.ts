import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { HttpTransportType, HubConnection, HubConnectionBuilder, LogLevel } from '@microsoft/signalr';
import {ToastService} from '../core/services/toast.service';
import { environment } from '../../environments/environment';
import { Notification } from '../shared/models/notification';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class NotificationsService {
  private http = inject(HttpClient);
  private toast = inject(ToastService);

  baseUrl = environment.apiUrl;
  hubUrl = environment.hubUrl;
  private hubConnection?: HubConnection;

  /**
   * Opens the notification hub as the signed-in user. The server addresses messages by the user id
   * in the access token, so there is nothing to subscribe to explicitly.
   */
  startConnection(accessToken: string) {
    this.stopConnection();

    this.hubConnection = new HubConnectionBuilder()
      .withUrl(this.hubUrl, {
        accessTokenFactory: () => accessToken,
        skipNegotiation: true,
        transport: HttpTransportType.WebSockets
      })
      .withAutomaticReconnect()
      .configureLogging(environment.production ? LogLevel.Warning : LogLevel.Information)
      .build();

    this.hubConnection.on('SendMessage', (notification: Notification) => {
      this.toast.info(notification.text, 'New notification');
    });

    this.hubConnection.start()
      .catch(err => console.error('Could not connect to the notification hub', err));
  }

  stopConnection() {
    const connection = this.hubConnection;
    this.hubConnection = undefined;
    connection?.stop()
      .catch(err => console.error('Could not stop the notification hub connection', err));
  }

  getNotificationsByUserId(): Observable<Notification[]> {
    return this.http.get<Notification[]>(`${this.baseUrl}notifications/user/notifications`);
  }

  getUnreadNotificationsByUserId(): Observable<Notification[]> {
    return this.http.get<Notification[]>(`${this.baseUrl}notifications/user/notifications/unread`);
  }

  markNotificationAsRead(notificationId: string): Observable<void> {
    const headers = new HttpHeaders({ 'Content-Type': 'application/json' });
    return this.http.post<void>(`${this.baseUrl}notifications/mark-as-read`, JSON.stringify(notificationId), { headers });
  }
}
