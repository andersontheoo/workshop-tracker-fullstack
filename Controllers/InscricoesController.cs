using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkshopApi.Data;
using WorkshopApi.Models;


[ApiController]
[Route("api/[controller]")]
public class InscricoesController : ControllerBase
{
    private readonly AppDbContext _context;

    public InscricoesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Inscrever(InscricaoDto dto)
    {
        // 🔎 Verifica se já existe inscrição
        var existe = _context.ColaboradorWorkshops.Any(cw =>
            cw.ColaboradorId == dto.ColaboradorId &&
            cw.WorkshopId == dto.WorkshopId);

        if (existe)
            return BadRequest("Já inscrito neste workshop");

        // 🧱 Cria inscrição
        var inscricao = new ColaboradorWorkshop
        {
            ColaboradorId = dto.ColaboradorId,
            WorkshopId = dto.WorkshopId
        };

        _context.ColaboradorWorkshops.Add(inscricao);
        await _context.SaveChangesAsync();

        // 🔥 Buscar dados completos (nome e título)
        var colaborador = await _context.Colaboradores
            .FirstOrDefaultAsync(c => c.Id == dto.ColaboradorId);

        var workshop = await _context.Workshops
            .FirstOrDefaultAsync(w => w.Id == dto.WorkshopId);

        // 🎯 Criar resposta limpa (DTO)
        var response = new InscricaoResponseDto
        {
            Colaborador = colaborador?.Nome ?? "Desconhecido",
            Workshop = workshop?.Nome ?? "Desconhecido"
        };

        return Ok(response);
    }
}