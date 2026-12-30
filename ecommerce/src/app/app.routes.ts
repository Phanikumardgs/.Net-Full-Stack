import { Routes } from '@angular/router';
import { Register } from './pages/register/register';
import { Login } from './pages/login/login';
import { Dashboard } from './pages/dashboard/dashboard';
import { Products } from './pages/products/products';
import { Cart } from './pages/cart/cart';
import { Contact } from './pages/contact/contact';
import { About } from './pages/about/about';

export const routes: Routes = [
  {path: "", component:Register},
  {path: "login", component:Login},
  {path: "dashboard", component:Dashboard},
  {path: "products", component:Products},
  {path: "cart", component:Cart},
  {path: "contact", component:Contact},
  {path: "about", component:About},
];
