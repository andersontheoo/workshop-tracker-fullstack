import { Colaborador } from './colaborador';

export interface ColaboradorWorkshop {
  colaboradorId: number;
  workshopId: number;
  colaborador: Colaborador;
}

export interface Workshop {
  id: number;
  nome: string;
  dataRealizacao: string;
  descricao: string;
  colaboradorWorkshops: ColaboradorWorkshop[];
}
