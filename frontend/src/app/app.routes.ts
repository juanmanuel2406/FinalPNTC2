import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
  { path: 'dashboard', title: 'Dashboard | Gestor de tareas', loadComponent: () => import('./components/dashboard/dashboard.component').then(m => m.DashboardComponent) },
  { path: 'usuarios', title: 'Usuarios | Gestor de tareas', loadComponent: () => import('./components/usuarios/usuarios.component').then(m => m.UsuariosComponent) },
  { path: 'usuarios/nuevo', title: 'Nuevo usuario | Gestor de tareas', loadComponent: () => import('./components/usuario-form/usuario-form.component').then(m => m.UsuarioFormComponent) },
  { path: 'usuarios/:id', title: 'Detalle de usuario | Gestor de tareas', loadComponent: () => import('./components/usuario-detalle/usuario-detalle.component').then(m => m.UsuarioDetalleComponent) },
  { path: 'tareas', title: 'Tareas | Gestor de tareas', loadComponent: () => import('./components/tareas/tareas.component').then(m => m.TareasComponent) },
  { path: 'tareas/nueva', title: 'Nueva tarea | Gestor de tareas', loadComponent: () => import('./components/tarea-form/tarea-form.component').then(m => m.TareaFormComponent) },
  { path: 'tareas/:id/editar', title: 'Editar tarea | Gestor de tareas', loadComponent: () => import('./components/tarea-form/tarea-form.component').then(m => m.TareaFormComponent) },
  { path: '**', redirectTo: 'dashboard' }
];
