using AtAPI.Data;
using AtAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AtAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class MovimentacoesController : ControllerBase
{
    private readonly BancoDbContext _db;
    public MovimentacoesController(BancoDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> Get(int? contaId) => await _db.Movimentacoes.Include(m => m.TipoMovimentacao).Include(m => m.Conta)
        .AsNoTracking().Where(m => contaId == null || m.ContaId == contaId)
        .OrderByDescending(m => m.Data).Select(m => new { m.Id, m.ContaId, conta = m.Conta!.Numero, m.Valor, m.Descricao, m.Data, tipo = m.TipoMovimentacao!.Nome }).ToListAsync();

    [HttpGet("tipos")]
    public async Task<ActionResult<IEnumerable<TipoMovimentacao>>> Tipos() => await _db.TiposMovimentacao.AsNoTracking().OrderBy(t => t.Nome).ToListAsync();
}
