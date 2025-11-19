import { Routes } from '@angular/router';
import { ProductCreateComponent } from './components/product-create/product-create.component';
import { UserRegisterComponent } from './components/user-register/user-register.component';

export const routes: Routes = [
  { path: 'create', component: ProductCreateComponent },
  { path: 'register', component: UserRegisterComponent },
  { path: '', redirectTo: 'register', pathMatch: 'full' },
];
