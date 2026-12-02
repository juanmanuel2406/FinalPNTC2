import { Component, DestroyRef, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { UsuarioService } from '../../services/usuario.service';
import { Usuario } from '../../models/usuario';
import { mensajeError } from '../../shared/form-utils';

@Component({ selector: 'app-usuario-detalle', standalone: true, imports: [DatePipe, RouterLink], templateUrl: './usuario-detalle.component.html' })
export class UsuarioDetalleComponent {
  private readonly service = inject(UsuarioService);
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  readonly usuario = signal<Usuario | null>(null);
  readonly cargando = signal(true);
  readonly error = signal('');
  constructor() { this.cargar(); }
  cargar() {
    this.cargando.set(true); this.error.set('');
    this.service.getById(Number(this.route.snapshot.paramMap.get('id'))).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: usuario => { this.usuario.set(usuario); this.cargando.set(false); },
      error: error => { this.error.set(mensajeError(error)); this.cargando.set(false); }
    });
  }
}
