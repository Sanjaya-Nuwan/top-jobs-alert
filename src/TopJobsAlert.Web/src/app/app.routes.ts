import { Routes } from '@angular/router';
import { authGuard, guestGuard } from './guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: '/dashboard', pathMatch: 'full' },
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () => import('./pages/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'register',
    canActivate: [guestGuard],
    loadComponent: () => import('./pages/register/register.component').then(m => m.RegisterComponent)
  },
  {
    path: 'dashboard',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/dashboard/dashboard.component').then(m => m.DashboardComponent)
  },
  {
    path: 'triggers/new',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/trigger-form/trigger-form.component').then(m => m.TriggerFormComponent)
  },
  {
    path: 'triggers/:id/edit',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/trigger-form/trigger-form.component').then(m => m.TriggerFormComponent)
  },
  { path: '**', redirectTo: '/dashboard' }
];
