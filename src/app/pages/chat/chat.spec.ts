import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { beforeEach, afterEach, describe, expect, it } from 'vitest';
import { API } from '../../core/api';
import { Chat } from './chat';

describe('Chat akışı', () => {
  let fixture: import('@angular/core/testing').ComponentFixture<Chat>;
  let chat: Chat;
  let http: HttpTestingController;
  const root = API + '/chat';
  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [Chat],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    fixture = TestBed.createComponent(Chat);
    chat = fixture.componentInstance;
    http = TestBed.inject(HttpTestingController);
    fixture.detectChanges();
    http.expectOne(root + '/suggestions/2').flush(['Şifremi nasıl yenilerim?']);
    http.expectOne(root + '/history').flush([]);
  });
  afterEach(async () => {
    await new Promise(resolve => setTimeout(resolve, 0));
    http.verify();
  });

  it('boş mesaj için sohbet açmaz', () => {
    chat.input = '   ';
    chat.send();
    expect(chat.sending()).toBe(false);
    expect(chat.messages()).toEqual([]);
  });

  it('çift gönderimde bir sohbet ve bir mesaj oluşturur', () => {
    chat.input = '  Merhaba ';
    chat.send();
    chat.input = 'Tekrar';
    chat.send();
    const start = http.expectOne({method: 'POST', url: root + '/history'});
    expect(start.request.body).toEqual({category: 2});
    start.flush({id: 17});
    http.expectOne({method: 'GET', url: root + '/history'}).flush([{id: 17, category: 2}]);
    const send = http.expectOne({method: 'POST', url: root + '/message'});
    expect(send.request.body).toEqual({message: 'Merhaba', chatHistoryId: 17});
    send.flush({message: 'Selam'});
    expect(chat.messages()).toEqual([{role:'user',content:'Merhaba'}, {role:'assistant',content:'Selam'}]);
    expect(chat.sending()).toBe(false);
  });

  it('sunucu hatasında taslağı geri getirir ve eski mesajları korur', () => {
    chat.open({id: 7, category: 2});
    http.expectOne(root + '/message/7').flush([{message:'Önceki',senderType:2}]);
    chat.input = 'Yeni soru';
    chat.send();
    http.expectOne(root + '/message').flush({error:'Zaman aşımı'}, {status:504,statusText:'Gateway Timeout'});
    expect(chat.messages()).toEqual([{role:'assistant',content:'Önceki'}]);
    expect(chat.input).toBe('Yeni soru');
    expect(chat.error()).toBe('Zaman aşımı');
    expect(chat.sending()).toBe(false);
  });
  it('geç gelen öneriler etkin kategoriyi değiştirmez', () => {
    chat.changeCategory(1);
    chat.changeCategory(3);
    http.expectOne(root + '/suggestions/3').flush([]);
    http.expectOne(root + '/suggestions/1').flush(['Genel soru']);
    expect(chat.suggestions()).toEqual([]);
    expect(chat.category).toBe(3);
  });

  it('kaynakları hem ilk yanıtta hem de geçmişte gösterir', () => {
    const info = { mode:'faq', sources:[{id:1,question:'Örnek SSS'}] };
    chat.currentId.set(7);
    chat.input='Soru';
    chat.send();
    http.expectOne(root + '/message').flush({message:'Yanıt', ...info});
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('details li').textContent).toContain('Örnek SSS');
    chat.open({id:7,category:2});
    http.expectOne(root + '/message/7').flush([{message:'Yanıt',senderType:2,...info}]);
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('details li').textContent).toContain('Örnek SSS');
    expect(fixture.nativeElement.querySelector('.answer-mode').textContent).toContain('Yerel SSS');
  });
});
