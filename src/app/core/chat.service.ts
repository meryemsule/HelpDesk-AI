import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { map } from 'rxjs';
import { API } from './api';

export interface HistoryItem { id: number; category: number }
export interface ReplyInfo {
  mode?: 'faq' | 'offline' | 'ai' | 'rag' | null;
  sources?: { id: number; question: string; score?: number | null }[];
}
export interface Msg extends ReplyInfo { role: 'user' | 'assistant'; content: string }

@Injectable({ providedIn: 'root' })
export class ChatService {
  private http = inject(HttpClient);
  private url = API + '/chat';
  suggestions(category: number) {
    return this.http.get<string[]>(this.url + '/suggestions/' + category);
  }
  create(category: number) {
    return this.http.post<{id: number}>(this.url + '/history', {category});
  }
  send(message: string, chatHistoryId: number) {
    return this.http.post<ReplyInfo & {message: string}>(this.url + '/message', { message, chatHistoryId });
  }
  histories() { return this.http.get<HistoryItem[]>(this.url + '/history'); }
  history(id: number) {
    return this.http.get<(ReplyInfo & {message: string; senderType: number})[]>(this.url + '/message/' + id)
      .pipe(map(rows => rows.map<Msg>(row => ({ role: row.senderType === 1 ? 'user' : 'assistant', content: row.message, mode: row.mode, sources: row.sources }))));
  }
  remove(id: number) { return this.http.delete(this.url + '/history/' + id); }
}
