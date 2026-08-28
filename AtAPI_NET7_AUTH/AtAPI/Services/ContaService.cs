using AtAPI.Data;
using AtAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AtAPI.Services;

public class ContaService
{
    private readonly BancoDbContext _db;
    public ContaService(BancoDbContext db) => _db = db;

    public async Task<Conta> CriarContaAsync(int clienteId, string numero)
    {
        if (await _db.Contas.AnyAsync(c => c.ClienteId == clienteId))
            throw new InvalidOperationException("O cliente já possui uma conta.");
        if (await _db.Contas.AnyAsync(c => c.Numero == numero))
            throw new InvalidOperationException("O número da conta já está cadastrado.");
        if (!await _db.Clientes.AnyAsync(c => c.Id == clienteId))
            throw new KeyNotFoundException("Cliente não encontrado.");

        var conta = new Conta { ClienteId = clienteId, Numero = numero, Saldo = 0, Status = StatusConta.EmAnalise };
        _db.Contas.Add(conta);
        await _db.SaveChangesAsync();
        return conta;
    }

    public async Task<(bool ok, string message)> AlterarStatusAsync(int contaId, StatusConta status)
    {
        var conta = await _db.Contas.FindAsync(contaId);
        if (conta is null) return (false, "Conta não encontrada.");
        conta.Status = status;
        await _db.SaveChangesAsync();
        return (true, "Status atualizado.");
    }
}
