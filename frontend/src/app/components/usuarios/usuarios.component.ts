import { Component, DestroyRef, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { UsuarioService } from '../../services/usuario.service';
import { Usuario } from '../../models/usuario';
import { mensajeError } from '../../shared/form-utils';

@Component({ selector: 'app-usuarios', standalone: true, imports: [RouterLink, DatePipe], templateUrl: './usuarios.component.html' })
export class UsuariosComponent {
  private readonly service = inject(UsuarioService);
  private readonly destroyRef = inject(DestroyRef);
  readonly usuarios = signal<Usuario[]>([]);
  readonly cargando = signal(false);
  readonly error = signal('');
  constructor() { this.cargar(); }
  cargar() {
    this.cargando.set(true); this.error.set('');
    this.service.getAll().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: usuarios => { this.usuarios.set(usuarios); this.cargando.set(false); },
      error: error => { this.error.set(mensajeError(error)); this.cargando.set(false); }
    });
  }
}
