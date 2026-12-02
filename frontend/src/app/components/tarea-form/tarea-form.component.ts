import { Component, DestroyRef, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { forkJoin, of } from 'rxjs';
import { TareaService } from '../../services/tarea.service';
import { UsuarioService } from '../../services/usuario.service';
import { Usuario } from '../../models/usuario';
import { ESTADOS, EstadoTarea, GuardarTareaDTO } from '../../models/tarea';
import { mensajeError, noSoloEspacios } from '../../shared/form-utils';

@Component({ selector: 'app-tarea-form', standalone: true, imports: [ReactiveFormsModule, RouterLink], templateUrl: './tarea-form.component.html' })
export class TareaFormComponent {
  private readonly fb = inject(FormBuilder);
  private readonly tareas = inject(TareaService);
  private readonly usuarioService = inject(UsuarioService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  readonly id = this.route.snapshot.paramMap.get('id');
  readonly estados = ESTADOS;
  readonly usuarios = signal<Usuario[]>([]);
  readonly cargando = signal(true);
  readonly cargado = signal(false);
  readonly guardando = signal(false);
  readonly error = signal('');
  readonly form = this.fb.nonNullable.group({
    titulo: ['', [Validators.required, noSoloEspacios, Validators.maxLength(150)]],
    descripcion: ['', Validators.maxLength(2000)],
    estado: this.fb.nonNullable.control<EstadoTarea>('Pendiente', Validators.required),
    usuarioAsignadoId: [0, [Validators.required, Validators.min(1)]]
  });

  constructor() { this.cargar(); }

  cargar() {
    this.cargando.set(true); this.cargado.set(false); this.error.set('');
    forkJoin({ usuarios: this.usuarioService.getAll(), tarea: this.id ? this.tareas.getById(Number(this.id)) : of(null) })
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: datos => {
          this.usuarios.set(datos.usuarios);
          if (datos.tarea) this.form.patchValue(datos.tarea);
          this.cargando.set(false); this.cargado.set(true);
        },
        error: error => { this.error.set(mensajeError(error)); this.cargando.set(false); }
      });
  }

  guardar() {
    if (this.guardando() || !this.cargado()) return;
    this.form.markAllAsTouched();
    if (this.form.invalid) return;
    this.guardando.set(true); this.error.set('');
    const valores = this.form.getRawValue();
    const dto: GuardarTareaDTO = { ...valores, titulo: valores.titulo.trim(), descripcion: valores.descripcion.trim() };
    const operacion = this.id ? this.tareas.update(Number(this.id), dto) : this.tareas.create(dto);
    operacion.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => { void this.router.navigate(['/tareas']); },
      error: error => { this.error.set(mensajeError(error)); this.guardando.set(false); }
    });
  }
}
