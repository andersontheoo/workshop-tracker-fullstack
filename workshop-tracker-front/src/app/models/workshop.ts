import { Colaborador } from './colaborador'; // Importa a interface que você já criou

export interface Workshop {
  id: number;
  nome: string;
  dataRealizacao: Date;
  descricao: string;
  colaboradores: Colaborador[]; // Aqui você diz que é um array/lista de colaboradores
}
