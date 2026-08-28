using AtAPI.Data;
using AtAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AtAPI.Controllers;

public record EmprestimoRequest(int ContaId, decimal Valor, decimal Juros, int NumeroParcelas);

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class EmprestimosController : ControllerBase
{
    private readonly BancoDbContext _db;
    private readonly EmprestimoService _service;
    public EmprestimosController(BancoDbContext db, EmprestimoService service) { _db = db; _service = service; }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> Get() => await _db.Emprestimos.Include(e => e.Conta).AsNoTracking()
        .Select(e => new { e.Id, e.ContaId, conta = e.Conta!.Numero, e.Valor, e.Juros, e.NumeroParcelas, e.ValorTotal, e.CriadoEm })
        .OrderByDescending(e => e.Id).ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<object>> Get(int id)
    {
        var e = await _db.Emprestimos.Include(x => x.Parcelas).Include(x => x.Conta).FirstOrDefaultAsync(x => x.Id == id);
        return e is null ? NotFound() : Ok(e);
    }

    [HttpPost]
    public async Task<ActionResult<object>> Post(EmprestimoRequest input)
    {
        try
        {
            var e = await _service.SimularOuContratarAsync(input.ContaId, input.Valor, input.Juros, input.NumeroParcelas);
            return CreatedAtAction(nameof(Get), new { id = e.Id }, e);
        }
        catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
    }

    [HttpPatch("parcelas/{id:int}/pagar")]
    public async Task<IActionResult> PagarParcela(int id)
    {
        var parcela = await _db.Parcelas.Include(p => p.Emprestimo).ThenInclude(e => e!.Conta).FirstOrDefaultAsync(p => p.Id == id);
        if (parcela is null) return NotFound();
        if (parcela.Paga) return Conflict("Parcela já paga.");
        var conta = parcela.Emprestimo!.Conta!;
        if (conta.Saldo < parcela.Valor) return BadRequest("Saldo insuficiente para pagar a parcela.");
        conta.Saldo -= parcela.Valor;
        parcela.Paga = true;
        await _db.SaveChangesAsync();
        return Ok(new { mensagem = "Parcela paga.", saldo = conta.Saldo });
    }
}
