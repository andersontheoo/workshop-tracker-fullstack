import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, retry, delay } from 'rxjs';
import { Workshop } from '../models/workshop';
import { Colaborador } from '../models/colaborador';

@Injectable({
  providedIn: 'root'
})
export class WorkshopService {
  private apiUrl = 'http://localhost:5050/api';

  constructor(private http: HttpClient) { }

  getWorkshops(): Observable<Workshop[]> {
    return this.http.get<Workshop[]>(`${this.apiUrl}/Workshops`).pipe(
      retry(2),
      delay(50)
    );
  }

    // ✅ CRIAR WORKSHOP
  createWorkshop(workshop: Workshop) {
    return this.http.post(
      `${this.apiUrl}/Workshops`,
      workshop
    );
  }

  // ✅ EDITAR WORKSHOP
  updateWorkshop(id: number, workshop: Workshop) {
    return this.http.put(
      `${this.apiUrl}/Workshops/${id}`,
      workshop
    );
  }

  // ✅ EXCLUIR WORKSHOP
  deleteWorkshop(id: number) {
    return this.http.delete(
      `${this.apiUrl}/Workshops/${id}`
    );
  }

  getColaboradores(): Observable<Colaborador[]> {
    return this.http.get<Colaborador[]>(`${this.apiUrl}/Colaboradores`).pipe(
      retry(2),
      delay(50)
    );
  }

    // ✅ CRIAR COLABORADOR
    createColaborador(colaborador: Colaborador) {
      return this.http.post(
        `${this.apiUrl}/Colaboradores`,
        colaborador
      );
    }

    // ✅ EDITAR COLABORADOR
    updateColaborador(id: number, colaborador: Colaborador) {
      return this.http.put(
        `${this.apiUrl}/Colaboradores/${id}`,
        colaborador
      );
    }

    // ✅ DELETAR COLABORADOR
    deleteColaborador(id: number) {
      return this.http.delete(
        `${this.apiUrl}/Colaboradores/${id}`
      );
    }

  getWorkshopById(id: number): Observable<Workshop> {
    return this.http.get<Workshop>(`${this.apiUrl}/Workshops/${id}`).pipe(
      retry(2)
    );
  }

  // ✅ ADICIONAR COLABORADOR
  addColaborador(workshopId: number, colaboradorId: number) {
    return this.http.post(
      `${this.apiUrl}/Workshops/${workshopId}/colaboradores/${colaboradorId}`,
      {}
    );
  }

  // ✅ REMOVER COLABORADOR
  removeColaborador(workshopId: number, colaboradorId: number) {
    return this.http.delete(
      `${this.apiUrl}/Workshops/${workshopId}/colaboradores/${colaboradorId}`
    );
  }
}
