import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { it, expect } from 'vitest';
import { Admin } from './admin';
import { API } from '../../core/api';

it('Yönetici oturumunu koruyarak kullanıcı ekler ve işlem kayıtlarını görüntüler', () => {
  TestBed.configureTestingModule({imports:[Admin],providers:[provideHttpClient(),provideHttpClientTesting(),provideRouter([])]});
  const f = TestBed.createComponent(Admin);
  const http = TestBed.inject(HttpTestingController);
  const url = API+'/user/users';
  f.detectChanges();
  http.expectOne(url).flush([]);
  const panel = f.componentInstance;
  panel.edit();
  Object.assign(panel.draft!,{firstName:'Ayşe',lastName:'Test',email:'test@example.test',password:crypto.randomUUID()});
  panel.save();
  http.expectOne({method:'POST',url}).flush({id:7});
  http.expectOne(url).flush([{id:7,role:'User',firstName:'Ayşe',lastName:'Test'}]);
  f.detectChanges();
  expect(f.nativeElement.textContent).toContain('Ayşe Test');
  panel.load(true);
  http.expectOne(API+'/user/logs').flush([{method:'POST',route:'api/user/users',status:200,ms:11}]);
  f.detectChanges();
  expect(f.nativeElement.textContent).toContain('api/user/users');
  http.verify();
});
