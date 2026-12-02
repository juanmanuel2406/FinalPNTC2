import { Component, DestroyRef, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { UsuarioService } from '../../services/usuario.service';
import { mensajeError, noSoloEspacios } from '../../shared/form-utils';

@Component({ selector: 'app-usuario-form', standalone: true, imports: [ReactiveFormsModule, RouterLink], templateUrl: './usuario-form.component.html' })
export class UsuarioFormComponent {
  private readonly fb = inject(FormBuilder);
  private readonly service = inject(UsuarioService);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  readonly guardando = signal(false);
  readonly error = signal('');
  readonly form = this.fb.nonNullable.group({
    nombre: ['', [Validators.required, noSoloEspacios, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(254)]]
  });

  guardar() {
    if (this.guardando()) return;
    this.form.markAllAsTouched();
    if (this.form.invalid) return;
    this.guardando.set(true); this.error.set('');
    const datos = this.form.getRawValue();
    this.service.create({ nombre: datos.nombre.trim(), email: datos.email.trim() })
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: () => { void this.router.navigate(['/usuarios']); },
        error: error => { this.error.set(mensajeError(error)); this.guardando.set(false); }
      });
  }
}
