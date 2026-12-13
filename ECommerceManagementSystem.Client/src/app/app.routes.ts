
import { Routes } from '@angular/router';

import { Home } from './pages/home/home';
import { CategoryManagement } from './pages/category-management/category-management';
import { ProductManagement } from './pages/product-management/product-management';
import { Register } from './pages/register/register';
import { Login } from './pages/login/login';
import { Cart } from './pages/cart/cart';
import { authGuard } from './guards/auth-guard';
import { roleGuard } from './guards/role-guard';
import { Checkout } from './pages/checkout/checkout';
import { OrderConfirmation } from './pages/order-confirmation/order-confirmation';
import { OrderHistoryComponent } from './pages/order-history/order-history';
import { OrderDetailsComponent } from './pages/order-details/order-details';
import { AdminDashboard } from './pages/admin-dashboard/admin-dashboard';
import { AdminInventory } from './pages/admin-inventory/admin-inventory';
import { AdminOrders } from './pages/admin-orders/admin-orders';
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
  {
  path: 'cart',
  component: Cart,
  canActivate: [authGuard, roleGuard],
  data: { roles: ['Customer'] }
},
{
  path: 'checkout',
  component: Checkout,
  canActivate: [authGuard, roleGuard],
  data: { roles: ['Customer'] }
},
{
  path: 'order-confirmation',
  component: OrderConfirmation,
  canActivate: [authGuard, roleGuard],
  data: { roles: ['Customer'] }
},
{
  path: 'orders/:orderId',
  component: OrderDetailsComponent,
  canActivate: [authGuard, roleGuard],
  data: { roles: ['Customer'] }
},
{
  path: 'orders',
  component: OrderHistoryComponent,
  canActivate: [authGuard, roleGuard],
  data: { roles: ['Customer'] }
},
{
  path: 'admin/dashboard',
  component: AdminDashboard,
  canActivate: [authGuard, roleGuard],
  data: { roles: ['Admin'] }
},
{
  path: 'admin/inventory',
  component: AdminInventory,
  canActivate: [authGuard, roleGuard],
  data: { roles: ['Admin'] }
},
{
  path: 'admin/orders',
  component: AdminOrders,
  canActivate: [authGuard, roleGuard],
  data: { roles: ['Admin'] }
},
  { path: 'register', component: Register },
  { path: 'login', component: Login },
  { path: '**', redirectTo: 'login' }
];
