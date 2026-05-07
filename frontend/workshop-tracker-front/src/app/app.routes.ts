import { Routes } from '@angular/router';
import { WorkshopListComponent } from './components/workshop-list/workshop-list.component';
import { ColaboradorListComponent } from './components/colaborador-list/colaborador-list.component';
import { WorkshopDetailsComponent } from './components/workshop-details/workshop-details.component';

export const routes: Routes = [
  { path: 'workshops', component: WorkshopListComponent },
  { path: 'workshops/:id', component: WorkshopDetailsComponent },
  { path: 'colaboradores', component: ColaboradorListComponent },
  { path: '', redirectTo: '/workshops', pathMatch: 'full' }, // Redireciona a página inicial para workshops
  { path: '**', redirectTo: '/workshops' } // Caso o usuário digite algo errado, volta para a lista
];
