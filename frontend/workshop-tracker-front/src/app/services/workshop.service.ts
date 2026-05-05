import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, retry, delay } from 'rxjs';
import { Workshop } from '../models/workshop';
import { Colaborador } from '../models/colaborador';

@Injectable({
  providedIn: 'root'
})
export class WorkshopService {
  // Usar 127.0.0.1 é mais estável que 'localhost' em alguns sistemas
  private apiUrl = 'http://127.0.0.1:5050/api';

  constructor(private http: HttpClient) { }

  getWorkshops(): Observable<Workshop[]> {
    return this.http.get<Workshop[]>(`${this.apiUrl}/workshops`).pipe(
      retry(2),
      delay(50)
    );
  }

  getColaboradores(): Observable<Colaborador[]> {
    return this.http.get<Colaborador[]>(`${this.apiUrl}/colaboradores`).pipe(
      retry(2),
      delay(50)
    );
  }

  getWorkshopById(id: number): Observable<Workshop> {
    return this.http.get<Workshop>(`${this.apiUrl}/workshops/${id}`);
  }
}
