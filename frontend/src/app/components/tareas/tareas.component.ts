import { Component, DestroyRef, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Subscription } from 'rxjs';
import { TareaService } from '../../services/tarea.service';
import { ESTADOS, EstadoTarea, Tarea } from '../../models/tarea';
import { mensajeError } from '../../shared/form-utils';

@Component({ selector: 'app-tareas', standalone: true, imports: [RouterLink, ReactiveFormsModule, DatePipe], templateUrl: './tareas.component.html' })
export class TareasComponent {
  private readonly service = inject(TareaService);
  private readonly destroyRef = inject(DestroyRef);
  private consulta?: Subscription;
  readonly estados = ESTADOS;
  readonly filtro = new FormControl<EstadoTarea | ''>('', { nonNullable: true });
  readonly tareas = signal<Tarea[]>([]);
  readonly cargando = signal(false);
  readonly error = signal('');
  readonly mensaje = signal('');
  readonly eliminando = signal(false);
  readonly seleccionada = signal<Tarea | null>(null);

  constructor() {
    this.filtro.valueChanges.pipe(takeUntilDestroyed()).subscribe(() => { this.mensaje.set(''); this.cargar(); });
    this.cargar();
  }

  cargar() {
    this.consulta?.unsubscribe();
    this.cargando.set(true); this.error.set('');
    const estado = this.filtro.value;
    const consulta = estado ? this.service.getByEstado(estado) : this.service.getAll();
    this.consulta = consulta.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: tareas => { this.tareas.set(tareas); this.cargando.set(false); },
      error: error => { this.error.set(mensajeError(error)); this.cargando.set(false); }
    });
  }

  confirmarEliminar() {
    const tarea = this.seleccionada();
    if (!tarea || this.eliminando()) return;
    this.eliminando.set(true); this.error.set('');
    this.service.delete(tarea.id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => { this.seleccionada.set(null); this.eliminando.set(false); this.mensaje.set('Tarea eliminada correctamente.'); this.cargar(); },
      error: error => { this.seleccionada.set(null); this.eliminando.set(false); this.error.set(mensajeError(error)); }
    });
  }
}
