import { Component, OnInit } from '@angular/core';
import { WorkshopService } from '../../services/workshop.service';
import { Workshop } from '../../models/workshop';
import { Observable } from 'rxjs'; // Importação necessária
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-workshop-list',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './workshop-list.component.html'
})
export class WorkshopListComponent implements OnInit {
  // O '$' no final é uma convenção para indicar que é um fluxo de dados (Observable)
  workshops$!: Observable<Workshop[]>;

  constructor(private workshopService: WorkshopService) {}

  ngOnInit(): void {
    // Apenas vinculamos a chamada. O Angular cuidará do "subscribe" sozinho no HTML.
    this.workshops$ = this.workshopService.getWorkshops();
  }
}
