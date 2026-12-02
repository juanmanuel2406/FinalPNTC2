export interface Usuario {
  id: number;
  nombre: string;
  email: string;
  fechaAlta: string;
}

export interface CrearUsuarioDTO {
  nombre: string;
  email: string;
}
