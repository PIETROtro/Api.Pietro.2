using AtAPI.Data;
using AtAPI.Models;
using AtAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AtAPI.Controllers;

public record ContaRequest(int ClienteId, string Numero);
public record StatusContaRequest(StatusConta Status);

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ContasController : ControllerBase
{
    private readonly BancoDbContext _db;
    private readonly ContaService _service;
    public ContasController(BancoDbContext db, ContaService service) { _db = db; _service = service; }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> Get() => await _db.Contas.Include(c => c.Cliente).AsNoTracking()
        .Select(c => new { c.Id, c.Numero, c.Saldo, status = c.Status.ToString(), c.ClienteId, cliente = c.Cliente!.Nome, c.CriadaEm })
        .ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<object>> Get(int id)
    {
        var c = await _db.Contas.Include(x => x.Cliente).Include(x => x.Movimentacoes).Include(x => x.Emprestimos).FirstOrDefaultAsync(x => x.Id == id);
        if (c is null) return NotFound();
        return Ok(new { c.Id, c.Numero, c.Saldo, status = c.Status.ToString(), cliente = c.Cliente!.Nome, c.Movimentacoes, c.Emprestimos });
    }

    [HttpPost]
    public async Task<ActionResult<Conta>> Post(ContaRequest input)
    {
        try { var c = await _service.CriarContaAsync(input.ClienteId, input.Numero.Trim()); return CreatedAtAction(nameof(Get), new { id = c.Id }, c); }
        catch (KeyNotFoundException e) { return NotFound(e.Message); }
        catch (InvalidOperationException e) { return Conflict(e.Message); }
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> Status(int id, StatusContaRequest input)
    {
        var result = await _service.AlterarStatusAsync(id, input.Status);
        return result.ok ? Ok(new { mensagem = result.message }) : NotFound(result.message);
    }
}
