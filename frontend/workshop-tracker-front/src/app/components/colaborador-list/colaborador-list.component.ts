import { Component, OnInit } from '@angular/core';
import { WorkshopService } from '../../services/workshop.service';
import { Colaborador } from '../../models/colaborador';
import { CommonModule } from '@angular/common';
import { Observable } from 'rxjs'; // Importe o Observable

@Component({
  selector: 'app-colaborador-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './colaborador-list.component.html',
  styleUrl: './colaborador-list.component.css'
})
export class ColaboradorListComponent implements OnInit {
  // Mudamos para um Observable (convenção usa $ no final)
  colaboradores$!: Observable<Colaborador[]>;

  constructor(private workshopService: WorkshopService) {}

  ngOnInit(): void {
    // Apenas atribuímos o fluxo de dados, o HTML cuidará do resto
    this.colaboradores$ = this.workshopService.getColaboradores();
  }
}
