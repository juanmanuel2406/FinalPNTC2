import { Component, DestroyRef, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { DashboardService } from '../../services/dashboard.service';
import { Dashboard } from '../../models/dashboard';
import { mensajeError } from '../../shared/form-utils';

@Component({ selector: 'app-dashboard', standalone: true, imports: [RouterLink], templateUrl: './dashboard.component.html' })
export class DashboardComponent {
  private readonly service = inject(DashboardService);
  private readonly destroyRef = inject(DestroyRef);
  readonly resumen = signal<Dashboard | null>(null);
  readonly cargando = signal(false);
  readonly error = signal('');

  constructor() { this.cargar(); }

  cargar() {
    this.cargando.set(true);
    this.error.set('');
    this.service.getResumen().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: datos => { this.resumen.set(datos); this.cargando.set(false); },
      error: error => { this.error.set(mensajeError(error)); this.cargando.set(false); }
    });
  }

  porcentaje(cantidad: number) {
    const total = this.resumen()?.totalTareas ?? 0;
    return total ? Math.round(cantidad * 100 / total) : 0;
  }
}
