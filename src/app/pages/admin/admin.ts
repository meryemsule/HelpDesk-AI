import { Component, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../core/auth.service';
import { API } from '../../core/api';

interface Account { id:number; firstName:string; lastName:string; email:string; role:string }
interface Entry { at:string; method:string; route:string; status:number; ms:number; userId:string|null; target:number|null }
const usersUrl = API + '/user/users';

@Component({
  selector:'app-admin', imports:[FormsModule, RouterLink, DatePipe],
  templateUrl:'./admin.html', styleUrl:'./admin.css'
})
export class Admin {
  private http = inject(HttpClient);
  private router = inject(Router);
  private auth = inject(AuthService);
  users = signal<Account[]>([]);
  logs = signal<Entry[]>([]);
  activity = false;
  busy = signal(false);
  error = signal('');
  notice = signal('');
  search = '';
  draft?: { id:number; firstName:string; lastName:string; email:string; password:string };

  ngOnInit() { this.load(false); }
  logout() { this.auth.logout(); this.router.navigate(['/login']); }
  fail = (e:HttpErrorResponse) => {
    this.busy.set(false);
    if (e.status === 401 || e.status === 403) { this.logout(); return; }
    this.error.set(e.error?.error || (e.status === 400 && typeof e.error === 'string' ? e.error : 'İşlem tamamlanamadı. Bilgileri kontrol edip tekrar dene.'));
  };
  load(activity:boolean, message = '') {
    this.activity = activity;
    this.draft = undefined;
    this.notice.set(message);
    this.error.set('');
    this.busy.set(true);
    if (activity) this.http.get<Entry[]>(API + '/user/logs').subscribe({
      next: rows => { this.logs.set(rows); this.busy.set(false); }, error:this.fail
    });
    else this.http.get<Account[]>(usersUrl).subscribe({
      next: rows => { this.users.set(rows); this.busy.set(false); }, error:this.fail
    });
  }
  filtered() {
    const q = this.search.trim().toLocaleLowerCase('tr');
    return this.users().filter(u => [u.firstName,u.lastName,u.email].join(' ').toLocaleLowerCase('tr').includes(q));
  }
  edit(u?:Account) {
    this.error.set(''); this.notice.set('');
    this.draft = { id:u?.id ?? 0, firstName:u?.firstName ?? '', lastName:u?.lastName ?? '', email:u?.email ?? '', password:'' };
  }
  save() {
    const d = this.draft;
    if (!d || this.busy()) return;
    const body = { firstName:d.firstName.trim(), lastName:d.lastName.trim(), email:d.email.trim() };
    this.busy.set(true);
    const request = d.id ? this.http.put(usersUrl+'/'+d.id,body) : this.http.post(usersUrl,{...body,password:d.password});
    request.subscribe({next:()=> { this.search=''; this.load(false,d.id?'Kullanıcı güncellendi.':'Kullanıcı eklendi.'); },error:this.fail});
  }
  remove(u:Account) {
    if (u.role === 'Admin' || !confirm(u.email+' hesabı ve tüm sohbetleri kalıcı olarak silinsin mi?')) return;
    this.busy.set(true);
    this.http.delete(usersUrl+'/'+u.id,{responseType:'text'}).subscribe({
      next:()=>this.load(false,'Kullanıcı silindi.'),error:this.fail
    });
  }
}
