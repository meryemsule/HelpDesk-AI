import { of, switchMap } from 'rxjs';
import { Component, ElementRef, OnInit, inject, signal, viewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { AuthService } from '../../core/auth.service';
import { ChatService, HistoryItem, Msg } from '../../core/chat.service';

@Component({
  selector: 'app-chat',
  imports: [FormsModule],
  templateUrl: './chat.html',
  styleUrl: './chat.css',
})
export class Chat implements OnInit {
  private api = inject(ChatService);
  private auth = inject(AuthService);
  readonly router = inject(Router);

  histories = signal<HistoryItem[]>([]);
  messages = signal<Msg[]>([]);
  currentId = signal<number | null>(null);
  category = 2;
  categories = ['', 'Genel', 'Teknik', 'İnsan Kaynakları'];
  error = signal('');
  sending = signal(false);
  input = '';
  user = this.auth.user;
  scroller = viewChild<ElementRef<HTMLDivElement>>('scroller');

  drawer = signal(false);
  collapsed = signal(false);
  draft = viewChild.required<ElementRef<HTMLTextAreaElement>>('draft');

  resize() {
    const field = this.draft().nativeElement;
    field.style.height = 'auto';
    field.style.height = Math.min(field.scrollHeight, 160) + 'px';
  }

  suggestions = signal<string[]>([]);
  readonly labels = { faq: 'Yerel SSS', ai: 'Yapay zekâ', rag: 'Vektör aramalı yapay zekâ', offline: 'Eşleşme yok' };

  changeCategory(category: number) {
    this.category = category;
    this.suggestions.set([]);
    this.api.suggestions(category).subscribe({
      next: questions => {
        if (category === this.category) this.suggestions.set(questions);
      },
      error: () => { /* Suggestions are optional. Manual input remains available. */ }
    });
  }

  suggest(question: string) {
    this.input = question;
    this.draft().nativeElement.focus();
    setTimeout(() => this.resize());
  }

  keydown(event: KeyboardEvent) {
    if (event.key === 'Enter' && !event.shiftKey && !event.isComposing) {
      event.preventDefault();
      this.send();
    }
  }

  ngOnInit() { this.loadHistories(); this.changeCategory(this.category); }

  fail = (e: {status: number; error?: {error?: string}}) => {
    this.sending.set(false);
    if (e.status === 401) this.logout();
    else this.error.set(e.error?.error ?? 'İşlem tamamlanamadı. API bağlantısını kontrol edin.');
  };

  loadHistories() {
    this.api.histories().subscribe({ next: h => this.histories.set(h), error: this.fail });
  }

  newChat() {
    if (this.sending()) return;
    this.drawer.set(false);
    this.currentId.set(null);
    this.messages.set([]);
    this.error.set('');
    this.input = '';
    setTimeout(() => this.resize());
  }

  open(h: HistoryItem) {
    if (this.sending()) return;
    this.sending.set(true);
    this.api.history(h.id).subscribe({ next: messages => {
      this.sending.set(false);
      this.newChat();
      if (this.category !== h.category) this.changeCategory(h.category);
      this.currentId.set(h.id);
      this.messages.set(messages);
      this.scroll();
    }, error: this.fail });
  }

  remove(id: number, ev: Event) {
    ev.stopPropagation();
    if (this.sending() || !confirm('Sohbet silinsin mi?')) return;
    this.api.remove(id).subscribe({ next: () => {
      if (this.currentId() === id) this.newChat();
      this.loadHistories();
    }, error: this.fail });
  }

  send() {
    const text = this.input.trim();
    if (!text || this.sending()) return;
    this.error.set('');
    this.sending.set(true);
    this.input = '';
    setTimeout(() => this.resize());
    this.messages.update(m => [...m, { role: 'user', content: text }]);
    this.scroll();
    const id = this.currentId();
    const history = id === null ? this.api.create(this.category) : of({id});
    history.pipe(switchMap(h => {
      this.currentId.set(h.id);
      if (id === null) this.loadHistories();
      return this.api.send(text, h.id);
    })).subscribe({
      next: r => {
        this.messages.update(m => [...m, { role: 'assistant', content: r.message, mode: r.mode, sources: r.sources }]);
        this.sending.set(false);
        this.scroll();
      },
      error: e => {
        this.messages.update(m => m.slice(0, -1));
        this.input = text;
        this.fail(e);
      },
    });
  }

  logout() { this.auth.logout(); this.router.navigate(['/login']); }

  private scroll() { setTimeout(() => { const el = this.scroller()?.nativeElement; if (el) el.scrollTop = el.scrollHeight; }); }
}
