import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { timeout } from 'rxjs';
import { Usuario, CrearUsuarioDTO } from '../models/usuario';

@Injectable({ providedIn: 'root' })
export class UsuarioService {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/usuarios';

  getAll() { return this.http.get<Usuario[]>(this.url).pipe(timeout(15000)); }
  getById(id: number) { return this.http.get<Usuario>(`${this.url}/${id}`).pipe(timeout(15000)); }
  create(dto: CrearUsuarioDTO) { return this.http.post<Usuario>(this.url, dto).pipe(timeout(15000)); }
}
