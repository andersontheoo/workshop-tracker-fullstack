namespace WorkshopApi.Models;
public class ColaboradorWorkshop
{
    public int ColaboradorId { get; set; }
    public Colaborador Colaborador { get; set; } = null!;

    public int WorkshopId { get; set; }
    public Workshop Workshop { get; set; } = null!;
}