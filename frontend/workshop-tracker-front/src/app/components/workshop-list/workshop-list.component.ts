import { Component, OnInit } from '@angular/core';
import { WorkshopService } from '../../services/workshop.service';
import { Workshop } from '../../models/workshop';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-workshop-list',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './workshop-list.component.html'
})
export class WorkshopListComponent implements OnInit {

  workshops: Workshop[] = [];

  novoWorkshop: Workshop = {
    id: 0,
    nome: '',
    dataRealizacao: '',
    descricao: '',
    colaboradorWorkshops: []
  };

  editando = false;

  constructor(private workshopService: WorkshopService) {}

  ngOnInit(): void {
    this.carregarWorkshops();
  }

  carregarWorkshops(): void {

    this.workshopService.getWorkshops().subscribe({
      next: (dados) => {
        this.workshops = dados;
      },
      error: (erro) => {
        console.error('Erro ao carregar workshops', erro);
      }
    });
  }

  salvarWorkshop(): void {

    if (this.editando) {

      this.workshopService
        .updateWorkshop(this.novoWorkshop.id, this.novoWorkshop)
        .subscribe(() => {

          this.carregarWorkshops();

          this.resetFormulario();
        });

    } else {

      this.workshopService
        .createWorkshop(this.novoWorkshop)
        .subscribe(() => {

          this.carregarWorkshops();

          this.resetFormulario();
        });
    }
  }

  editarWorkshop(workshop: Workshop): void {

    this.novoWorkshop = {
      ...workshop
    };

    this.editando = true;
  }

  excluirWorkshop(id: number): void {

    if (confirm('Deseja realmente excluir este workshop?')) {

      this.workshopService
        .deleteWorkshop(id)
        .subscribe(() => {

          this.carregarWorkshops();
        });
    }
  }

  cancelarEdicao(): void {

    this.resetFormulario();
  }

  resetFormulario(): void {

    this.novoWorkshop = {
      id: 0,
      nome: '',
      dataRealizacao: '',
      descricao: '',
      colaboradorWorkshops: []
    };

    this.editando = false;
  }
}
