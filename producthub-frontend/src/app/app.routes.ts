import { Routes } from '@angular/router';
import { ProductCreateComponent } from './components/product-create/product-create.component';
import { UserRegisterComponent } from './components/user-register/user-register.component';
import { UserLoginComponent } from './components/user-login/user-login.component';
import { authGuard } from './guards/auth-guard';
import { ProductListComponent } from './components/product-list/product-list.component';

export const routes: Routes = [
  { path: 'create', component: ProductCreateComponent,canActivate:[authGuard] },
  { path: 'all-products', component: ProductListComponent },
  { path: 'register', component: UserRegisterComponent },
  { path: 'login', component: UserLoginComponent },
  { path: '', redirectTo: 'login', pathMatch: 'full' },
];
