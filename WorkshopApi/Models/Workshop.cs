using System;
using System.Collections.Generic;

namespace WorkshopApi.Models
{
    public class Workshop
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public DateTime DataRealizacao { get; set; }
        public string Descricao { get; set; } = string.Empty;

        // Relacionamento com a entidade intermediária
        public List<ColaboradorWorkshop> ColaboradorWorkshops { get; set; } = new();
    }


    
    
}