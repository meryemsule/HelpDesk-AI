import { RenderMode, ServerRoute } from '@angular/ssr';

// Oturum localStorage'da tutulduğu için sayfalar tarayıcıda render edilir.
export const serverRoutes: ServerRoute[] = [{ path: '**', renderMode: RenderMode.Client }];
