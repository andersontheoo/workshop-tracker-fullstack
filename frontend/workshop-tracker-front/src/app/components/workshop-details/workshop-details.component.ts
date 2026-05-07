import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';

import { WorkshopService } from '../../services/workshop.service';
import { Workshop } from '../../models/workshop';
import { Colaborador } from '../../models/colaborador';

import { Observable } from 'rxjs';

@Component({
  selector: 'app-workshop-detail',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './workshop-details.component.html',
  styleUrl: './workshop-details.component.css'
})
export class WorkshopDetailsComponent implements OnInit {

  workshop$!: Observable<Workshop>;

  colaboradores: Colaborador[] = [];

  colaboradorSelecionado = 0;

  workshopId = 0;

  constructor(
    private route: ActivatedRoute,
    private workshopService: WorkshopService
  ) {}

  ngOnInit(): void {

    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (id) {

      this.workshopId = id;

      this.carregarWorkshop();

      this.workshopService.getColaboradores().subscribe({
        next: (dados) => {
          this.colaboradores = dados;
        }
      });
    }
  }

  carregarWorkshop(): void {

    this.workshop$ = this.workshopService.getWorkshopById(this.workshopId);
  }

  adicionarColaborador(): void {

    if (!this.colaboradorSelecionado) return;

    this.workshopService
      .addColaborador(this.workshopId, this.colaboradorSelecionado)
      .subscribe(() => {

        this.carregarWorkshop();

        this.colaboradorSelecionado = 0;
      });
  }

  removerColaborador(colaboradorId: number): void {

    this.workshopService
      .removeColaborador(this.workshopId, colaboradorId)
      .subscribe(() => {

        this.carregarWorkshop();
      });
  }
}
