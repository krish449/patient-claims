import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: 'patients', pathMatch: 'full' },
  {
    path: 'patients',
    loadComponent: () => import('./modules/patients/patient-list/patient-list.component').then(m => m.PatientListComponent)
  },
  {
    path: 'patients/new',
    loadComponent: () => import('./modules/patients/patient-form/patient-form.component').then(m => m.PatientFormComponent)
  },
  {
    path: 'patients/:id',
    loadComponent: () => import('./modules/patients/patient-detail/patient-detail.component').then(m => m.PatientDetailComponent)
  },
  {
    path: 'patients/:id/edit',
    loadComponent: () => import('./modules/patients/patient-form/patient-form.component').then(m => m.PatientFormComponent)
  },
  {
    path: 'providers',
    loadComponent: () => import('./modules/providers/provider-list/provider-list.component').then(m => m.ProviderListComponent)
  },
  {
    path: 'providers/new',
    loadComponent: () => import('./modules/providers/provider-form/provider-form.component').then(m => m.ProviderFormComponent)
  },
  {
    path: 'providers/:id',
    loadComponent: () => import('./modules/providers/provider-detail/provider-detail.component').then(m => m.ProviderDetailComponent)
  },
  {
    path: 'providers/:id/edit',
    loadComponent: () => import('./modules/providers/provider-form/provider-form.component').then(m => m.ProviderFormComponent)
  }
];
