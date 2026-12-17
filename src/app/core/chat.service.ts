import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { map } from 'rxjs';
import { API } from './api';

export interface HistoryItem { id: number; category: number }
export interface Msg { role: 'user' | 'assistant'; content: string }

@Injectable({ providedIn: 'root' })
export class ChatService {
  private http = inject(HttpClient);
  private url = API + '/chat';
  create(category: number) {
    return this.http.post<{id: number}>(this.url + '/history', {category});
  }
  send(message: string, chatHistoryId: number) {
    return this.http.post<{message: string}>(this.url + '/message', { message, chatHistoryId });
  }
  histories() { return this.http.get<HistoryItem[]>(this.url + '/history'); }
  history(id: number) {
    return this.http.get<{message: string; senderType: number}[]>(this.url + '/message/' + id)
      .pipe(map(rows => rows.map<Msg>(row => ({ role: row.senderType === 1 ? 'user' : 'assistant', content: row.message }))));
  }
  remove(id: number) { return this.http.delete(this.url + '/history/' + id); }
}
