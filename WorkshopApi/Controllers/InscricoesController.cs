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

    // ✅ GET - Listar todas as inscrições
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var inscricoes = await _context.ColaboradorWorkshops
            .Include(cw => cw.Colaborador)
            .Include(cw => cw.Workshop)
            .Select(cw => new InscricaoResponseDto
            {
                Colaborador = cw.Colaborador.Nome,
                Workshop = cw.Workshop.Nome
            })
            .ToListAsync();

        return Ok(inscricoes);
    }

    // ✅ POST - Criar nova inscrição
    [HttpPost]
    public async Task<IActionResult> Inscrever(InscricaoDto dto)
    {
        // Verifica se já existe inscrição
        var existe = await _context.ColaboradorWorkshops.AnyAsync(cw =>
            cw.ColaboradorId == dto.ColaboradorId &&
            cw.WorkshopId == dto.WorkshopId);

        if (existe)
            return BadRequest("Já inscrito neste workshop");

        // Criar inscrição
        var inscricao = new ColaboradorWorkshop
        {
            ColaboradorId = dto.ColaboradorId,
            WorkshopId = dto.WorkshopId
        };

        _context.ColaboradorWorkshops.Add(inscricao);
        await _context.SaveChangesAsync();

        //  Buscar dados completos
        var colaborador = await _context.Colaboradores
            .FirstOrDefaultAsync(c => c.Id == dto.ColaboradorId);

        var workshop = await _context.Workshops
            .FirstOrDefaultAsync(w => w.Id == dto.WorkshopId);

        //  Resposta
        var response = new InscricaoResponseDto
        {
            Colaborador = colaborador?.Nome ?? "Desconhecido",
            Workshop = workshop?.Nome ?? "Desconhecido"
        };

        return Ok(response);
    }
}