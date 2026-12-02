import { AbstractControl, ValidationErrors } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';

export function noSoloEspacios(control: AbstractControl): ValidationErrors | null {
  return typeof control.value === 'string' && control.value.trim().length === 0
    ? { required: true } : null;
}

export function mensajeError(error: unknown): string {
  if (error instanceof HttpErrorResponse) {
    if (error.status === 0 || error.status >= 500) return 'No se pudo conectar con el servidor. Volvé a intentar.';
    if (typeof error.error?.mensaje === 'string') return error.error.mensaje;
    if (error.error?.errors) {
      const mensajes = Object.values(error.error.errors).flat();
      if (mensajes.length) return mensajes.join(' ');
    }
    if (error.status === 404) return 'El registro no existe o ya fue eliminado.';
  }
  return 'No se pudo completar la operación. Volvé a intentar.';
}
