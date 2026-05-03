namespace WorkshopApi.Models;
using System.Collections.Generic;
public class Colaborador
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;

    public ICollection<ColaboradorWorkshop> ColaboradorWorkshops { get; set; } = new List<ColaboradorWorkshop>();
}