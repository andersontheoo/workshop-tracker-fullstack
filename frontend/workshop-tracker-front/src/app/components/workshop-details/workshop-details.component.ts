import { Component, OnInit } from '@angular/core'; // Verifique se isso está no topo
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { WorkshopService } from '../../services/workshop.service';
import { Workshop } from '../../models/workshop';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-workshop-detail',
  standalone: true,
  imports: [CommonModule, RouterModule], // O RouterModule é vital para o routerLink funcionar aqui
  templateUrl: './workshop-details.component.html',
  styleUrl: './workshop-details.component.css'
})
export class WorkshopDetailsComponent implements OnInit { // Verifique se o nome termina em 2 por engano
  workshop$!: Observable<Workshop>;

  constructor(
    private route: ActivatedRoute,
    private workshopService: WorkshopService
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (id) {
      this.workshop$ = this.workshopService.getWorkshopById(id);
    }
  }
}
