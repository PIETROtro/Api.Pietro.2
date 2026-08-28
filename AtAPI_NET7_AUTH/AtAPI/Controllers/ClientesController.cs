using AtAPI.Data;
using AtAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AtAPI.Controllers;

public record ClienteRequest(
    string Nome,
    string Cpf,
    int AgenciaId
);

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly BancoDbContext _db;

    public ClientesController(BancoDbContext db)
    {
        _db = db;
    }

    // GET: api/Clientes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> Get()
    {
        var clientes = await _db.Clientes
            .Include(c => c.Agencia)
            .Include(c => c.Conta)
            .AsNoTracking()
            .Select(c => new
            {
                c.Id,
                c.Nome,
                c.Cpf,
                c.AgenciaId,

                Agencia = c.Agencia != null
                    ? c.Agencia.Numero
                    : 0,

                ContaId = c.Conta != null
                    ? c.Conta.Id
                    : (int?)null,

                Saldo = c.Conta != null
                    ? c.Conta.Saldo
                    : 0m,

                Status = c.Conta != null
                    ? c.Conta.Status.ToString()
                    : "Sem conta"
            })
            .ToListAsync();

        return Ok(clientes);
    }

    // GET: api/Clientes/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<object>> Get(int id)
    {
        var cliente = await _db.Clientes
            .Include(c => c.Agencia)
            .Include(c => c.Conta)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cliente == null)
        {
            return NotFound(new
            {
                mensagem = "Cliente não encontrado."
            });
        }

        return Ok(new
        {
            cliente.Id,
            cliente.Nome,
            cliente.Cpf,
            cliente.AgenciaId,

            Agencia = cliente.Agencia != null
                ? cliente.Agencia.Numero
                : 0,

            Conta = cliente.Conta
        });
    }

    // POST: api/Clientes
    [HttpPost]
    public async Task<ActionResult<object>> Post([FromBody] ClienteRequest input)
    {
        if (string.IsNullOrWhiteSpace(input.Nome))
        {
            return BadRequest("O nome do cliente é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(input.Cpf))
        {
            return BadRequest("O CPF do cliente é obrigatório.");
        }

        var cpf = input.Cpf.Trim();

        var cpfExiste = await _db.Clientes
            .AnyAsync(c => c.Cpf == cpf);

        if (cpfExiste)
        {
            return Conflict("CPF já cadastrado.");
        }

        var agenciaExiste = await _db.Agencias
            .AnyAsync(a => a.Id == input.AgenciaId);

        if (!agenciaExiste)
        {
            return BadRequest("A agência informada não existe.");
        }

        var cliente = new Cliente
        {
            Nome = input.Nome.Trim(),
            Cpf = cpf,
            AgenciaId = input.AgenciaId
        };

        _db.Clientes.Add(cliente);

        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = cliente.Id },
            cliente
        );
    }

    // PUT: api/Clientes/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(
        int id,
        [FromBody] ClienteRequest input)
    {
        var cliente = await _db.Clientes
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cliente == null)
        {
            return NotFound("Cliente não encontrado.");
        }

        if (string.IsNullOrWhiteSpace(input.Nome))
        {
            return BadRequest("O nome do cliente é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(input.Cpf))
        {
            return BadRequest("O CPF do cliente é obrigatório.");
        }

        var cpf = input.Cpf.Trim();

        var cpfExiste = await _db.Clientes
            .AnyAsync(c =>
                c.Cpf == cpf &&
                c.Id != id);

        if (cpfExiste)
        {
            return Conflict("CPF já cadastrado para outro cliente.");
        }

        var agenciaExiste = await _db.Agencias
            .AnyAsync(a => a.Id == input.AgenciaId);

        if (!agenciaExiste)
        {
            return BadRequest("A agência informada não existe.");
        }

        cliente.Nome = input.Nome.Trim();
        cliente.Cpf = cpf;
        cliente.AgenciaId = input.AgenciaId;

        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Clientes/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var cliente = await _db.Clientes
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cliente == null)
        {
            return NotFound("Cliente não encontrado.");
        }

        _db.Clientes.Remove(cliente);

        await _db.SaveChangesAsync();

        return NoContent();
    }
}