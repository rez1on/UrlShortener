import { BrowserModule } from '@angular/platform-browser';
import { NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { RouterModule } from '@angular/router';
import { App } from './app';
import { NavMenuComponent } from './nav-menu/nav-menu';
import { LoginComponent } from './login/login';
import { UrlTableComponent } from './url-table/url-table';
import { UrlInfoComponent } from './url-info/url-info';
import { AuthGuard } from './guards/auth.guard';
import { AuthInterceptor } from './interceptors/auth.interceptor';

@NgModule({
  declarations: [
    App
  ],
  imports: [
    BrowserModule,
    HttpClientModule,
    FormsModule,

    NavMenuComponent,
    LoginComponent,
    UrlTableComponent,
    UrlInfoComponent,

    RouterModule.forRoot([
      { path: '', component: UrlTableComponent, pathMatch: 'full' },
      { path: 'login', component: LoginComponent },
      { path: 'info/:id', component: UrlInfoComponent, canActivate: [AuthGuard] },
    ])
  ],
  providers: [
    { provide: HTTP_INTERCEPTORS, useClass: AuthInterceptor, multi: true }
  ],
  bootstrap: [App]
})
export class AppModule { }
