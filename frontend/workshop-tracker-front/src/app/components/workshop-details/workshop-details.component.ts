import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';

import { WorkshopService } from '../../services/workshop.service';
import { Workshop } from '../../models/workshop';
import { Colaborador } from '../../models/colaborador';
import { ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'app-workshop-detail',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './workshop-details.component.html',
  styleUrl: './workshop-details.component.css'
})
export class WorkshopDetailsComponent implements OnInit {

  workshop: Workshop | null = null;
  colaboradores: Colaborador[] = [];

  colaboradorSelecionado = 0;
  workshopId = 0;

  constructor(
    private route: ActivatedRoute,
    private workshopService: WorkshopService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {

    this.route.paramMap.subscribe(params => {
      const id = Number(params.get('id'));

      if (!isNaN(id)) {
        this.workshopId = id;
        this.carregarWorkshop();
        this.carregarColaboradores();
      }
    });
  }

  carregarColaboradores(): void {
    this.workshopService.getColaboradores().subscribe({
      next: (dados) => this.colaboradores = dados,
      error: (erro) => console.error('Erro ao carregar colaboradores', erro)
    });
  }

  carregarWorkshop(): void {
    console.log('Iniciando carregamento...');

    this.workshopService.getWorkshopById(this.workshopId).subscribe({
      next: (dados) => {
        console.log('WORKSHOP RECEBIDO:', dados);
        this.workshop = dados;
        this.cdr.detectChanges();
      },
      error: (erro) => console.error('ERRO:', erro),
      complete: () => console.log('FINALIZOU')
    });
  }

  adicionarColaborador(): void {
    if (this.colaboradorSelecionado <= 0) return;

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
