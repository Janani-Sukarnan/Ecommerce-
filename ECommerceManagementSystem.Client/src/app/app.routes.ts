
import { Routes } from '@angular/router';
import { Home } from './pages/home/home';
import { CategoryManagement } from './pages/category-management/category-management';
import { ProductManagement } from './pages/product-management/product-management';
export const routes: Routes = [
  { path: '', component: Home },
  { path: 'categories', component: CategoryManagement },
  { path: 'products', component: ProductManagement },
  { path: '**', redirectTo: '' }
];
