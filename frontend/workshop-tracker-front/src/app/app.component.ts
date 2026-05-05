import { Component, signal } from '@angular/core';
import { RouterOutlet, RouterModule } from '@angular/router'; // Adicione RouterModule
import { CommonModule } from '@angular/common'; // Adicione CommonModule

@Component({
  selector: 'app-root',
  standalone: true, // Garante que o componente é standalone
  imports: [RouterOutlet, RouterModule, CommonModule], // Adicione eles aqui no array de imports
  templateUrl: './app.component.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('WORKSHOP-TRACKER-FRONT');
}
