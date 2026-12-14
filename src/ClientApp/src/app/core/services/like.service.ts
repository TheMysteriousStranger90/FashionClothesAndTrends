import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { LikeDislike } from '../../shared/models/like-dislike';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class LikeService {
  private http = inject(HttpClient);


  baseUrl = environment.apiUrl;

  addLikeDislike(likeDislike: LikeDislike): Observable<LikeDislike> {
    return this.http.post<LikeDislike>(`${this.baseUrl}likes`, likeDislike);
  }

  removeLikeDislike(likeDislikeId: string): Observable<LikeDislike> {
    return this.http.delete<LikeDislike>(`${this.baseUrl}likes/${likeDislikeId}`);
  }

  getLikesDislikesByUserId(userId: string): Observable<LikeDislike[]> {
    return this.http.get<LikeDislike[]>(`${this.baseUrl}likes/users/${userId}`);
  }

  getLikesDislikesByCommentId(commentId: string): Observable<LikeDislike[]> {
    return this.http.get<LikeDislike[]>(`${this.baseUrl}likes/comments/${commentId}`);
  }

  getLikesCount(commentId: string): Observable<number> {
    return this.http.get<number>(`${this.baseUrl}likes/comments/${commentId}/likes`);
  }

  getDislikesCount(commentId: string): Observable<number> {
    return this.http.get<number>(`${this.baseUrl}likes/comments/${commentId}/dislikes`);
  }
}
