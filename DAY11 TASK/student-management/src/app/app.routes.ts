import { Routes } from '@angular/router';

import { Home } from './components/home/home';
import { About } from './components/about/about';
import { Students } from './components/students/students';
import { StudentDetails } from './components/student-details/student-details';

export const routes: Routes = [

  // Default route
  {
    path: '',
    redirectTo: 'home',
    pathMatch: 'full'
  },

  // Static route
  {
    path: 'home',
    component: Home
  },

  // Static route
  {
    path: 'about',
    component: About
  },

  // Students route
  {
    path: 'students',
    component: Students
  },

  // Dynamic route
  {
    path: 'students/:id',
    component: StudentDetails
  },

  // Invalid URL
  {
    path: '**',
    redirectTo: 'home'
  }

];
