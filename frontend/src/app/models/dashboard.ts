export interface Dashboard {
  totalTareas: number;
  pendientes: number;
  enProgreso: number;
  finalizadas: number;
  usuarioConMasTareas: { id: number; nombre: string; cantidadTareas: number } | null;
}
