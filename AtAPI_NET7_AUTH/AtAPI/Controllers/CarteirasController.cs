using AtAPI.Data;
using AtAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AtAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CarteirasController : ControllerBase
{
    private readonly BancoDbContext _db;
    public CarteirasController(BancoDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Carteira>>> Get() => await _db.Carteiras.AsNoTracking().OrderBy(c => c.Nome).ToListAsync();

    [HttpPost]
    public async Task<ActionResult<Carteira>> Post(Carteira input)
    {
        if (string.IsNullOrWhiteSpace(input.Nome) || input.AporteInicial < 0) return BadRequest("Dados inválidos.");
        if (await _db.Carteiras.AnyAsync(c => c.Nome == input.Nome)) return Conflict("Carteira já cadastrada.");
        input.Id = 0; _db.Carteiras.Add(input); await _db.SaveChangesAsync();
        return Created("api/carteiras/" + input.Id, input);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, Carteira input)
    {
        var c = await _db.Carteiras.FindAsync(id); if (c is null) return NotFound();
        c.Nome = input.Nome; c.AporteInicial = input.AporteInicial; await _db.SaveChangesAsync(); return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await _db.Carteiras.FindAsync(id); if (c is null) return NotFound();
        _db.Carteiras.Remove(c); await _db.SaveChangesAsync(); return NoContent();
    }
}
