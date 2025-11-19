import { Routes } from '@angular/router';
import { ProductCreateComponent } from './components/product-create/product-create.component';

export const routes: Routes = [
  { path: 'create', component: ProductCreateComponent },
  { path: '', redirectTo: 'create', pathMatch: 'full' },
];
