export const ESTADOS = ['Pendiente', 'En Progreso', 'Finalizada'] as const;
export type EstadoTarea = typeof ESTADOS[number];

export interface GuardarTareaDTO {
  titulo: string;
  descripcion: string;
  estado: EstadoTarea;
  usuarioAsignadoId: number;
}

export interface Tarea extends GuardarTareaDTO {
  id: number;
  fechaCreacion: string;
  usuarioAsignadoNombre: string;
}
