import { Component, OnInit } from '@angular/core';
import { WorkshopService } from '../../services/workshop.service';
import { Colaborador } from '../../models/colaborador';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-colaborador-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './colaborador-list.component.html',
  styleUrl: './colaborador-list.component.css'
})
export class ColaboradorListComponent implements OnInit {

  colaboradores: Colaborador[] = [];

  novoColaborador: Colaborador = {
    id: 0,
    nome: ''
  };

  editando = false;

  constructor(private workshopService: WorkshopService) {}

  ngOnInit(): void {
    this.carregarColaboradores();
  }

  carregarColaboradores(): void {
    this.workshopService.getColaboradores().subscribe({
      next: (dados) => {
        this.colaboradores = dados;
      },
      error: (erro) => {
        console.error('Erro ao carregar colaboradores', erro);
      }
    });
  }

  salvarColaborador(): void {

    if (this.editando) {

      this.workshopService
        .updateColaborador(this.novoColaborador.id, this.novoColaborador)
        .subscribe(() => {

          this.carregarColaboradores();

          this.novoColaborador = {
            id: 0,
            nome: ''
          };

          this.editando = false;
        });

    } else {

      this.workshopService
        .createColaborador(this.novoColaborador)
        .subscribe(() => {

          this.carregarColaboradores();

          this.novoColaborador = {
            id: 0,
            nome: ''
          };
        });
    }
  }

  editarColaborador(colaborador: Colaborador): void {

    this.novoColaborador = {
      ...colaborador
    };

    this.editando = true;
  }

  excluirColaborador(id: number): void {

    if (confirm('Deseja realmente excluir este colaborador?')) {

      this.workshopService
        .deleteColaborador(id)
        .subscribe(() => {

          this.carregarColaboradores();
        });
    }
  }

  cancelarEdicao(): void {

    this.novoColaborador = {
      id: 0,
      nome: ''
    };

    this.editando = false;
  }
}
