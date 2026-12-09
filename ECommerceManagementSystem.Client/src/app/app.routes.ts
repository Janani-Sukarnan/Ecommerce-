
import { Routes } from '@angular/router';

import { Home } from './pages/home/home';
import { CategoryManagement } from './pages/category-management/category-management';
import { ProductManagement } from './pages/product-management/product-management';
import { Register } from './pages/register/register';
import { Login } from './pages/login/login';

import { authGuard } from './guards/auth-guard';
import { roleGuard } from './guards/role-guard';

export const routes: Routes = [
  {
    path: '',
    component: Home,
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Admin', 'Customer'] }
  },
  {
    path: 'categories',
    component: CategoryManagement,
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Admin'] }
  },
  {
    path: 'products',
    component: ProductManagement,
    canActivate: [authGuard, roleGuard],
    data: { roles: ['Admin', 'Customer'] }
  },
  { path: 'register', component: Register },
  { path: 'login', component: Login },
  { path: '**', redirectTo: 'login' }
];
