import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { timeout } from 'rxjs';
import { Tarea, GuardarTareaDTO, EstadoTarea } from '../models/tarea';

@Injectable({ providedIn: 'root' })
export class TareaService {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/tareas';

  getAll() { return this.http.get<Tarea[]>(this.url).pipe(timeout(15000)); }
  getById(id: number) { return this.http.get<Tarea>(`${this.url}/${id}`).pipe(timeout(15000)); }
  getByEstado(estado: EstadoTarea) { return this.http.get<Tarea[]>(`${this.url}/estado/${encodeURIComponent(estado)}`).pipe(timeout(15000)); }
  create(dto: GuardarTareaDTO) { return this.http.post<Tarea>(this.url, dto).pipe(timeout(15000)); }
  update(id: number, dto: GuardarTareaDTO) { return this.http.put<Tarea>(`${this.url}/${id}`, dto).pipe(timeout(15000)); }
  delete(id: number) { return this.http.delete<void>(`${this.url}/${id}`).pipe(timeout(15000)); }
}
