using AtAPI.Data;
using AtAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AtAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AgenciasController : ControllerBase
{
    private readonly BancoDbContext _db;
    public AgenciasController(BancoDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Agencia>>> Get() => await _db.Agencias.AsNoTracking().OrderBy(a => a.Numero).ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Agencia>> Get(int id)
    {
        var a = await _db.Agencias.FindAsync(id);
        return a is null ? NotFound() : Ok(a);
    }

    [HttpPost]
    public async Task<ActionResult<Agencia>> Post(Agencia input)
    {
        if (input.Numero <= 0 || string.IsNullOrWhiteSpace(input.Cidade) || input.SiglaEstado.Length != 2)
            return BadRequest("Número, cidade e sigla do estado são obrigatórios.");
        if (await _db.Agencias.AnyAsync(a => a.Numero == input.Numero)) return Conflict("Agência já cadastrada.");
        input.Id = 0;
        input.SiglaEstado = input.SiglaEstado.ToUpperInvariant();
        _db.Agencias.Add(input);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = input.Id }, input);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, Agencia input)
    {
        var a = await _db.Agencias.FindAsync(id);
        if (a is null) return NotFound();
        if (await _db.Agencias.AnyAsync(x => x.Numero == input.Numero && x.Id != id)) return Conflict("Outra agência já usa esse número.");
        a.Numero = input.Numero; a.Cidade = input.Cidade; a.SiglaEstado = input.SiglaEstado.ToUpperInvariant();
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var a = await _db.Agencias.FindAsync(id);
        if (a is null) return NotFound();
        if (await _db.Clientes.AnyAsync(c => c.AgenciaId == id)) return Conflict("Não é possível excluir agência vinculada a clientes.");
        _db.Agencias.Remove(a); await _db.SaveChangesAsync(); return NoContent();
    }
}
