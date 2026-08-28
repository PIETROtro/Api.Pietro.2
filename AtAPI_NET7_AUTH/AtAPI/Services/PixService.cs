using AtAPI.Data;
using AtAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AtAPI.Services;

public record PixResult(bool Sucesso, string Mensagem, decimal Saldo);

public class PixService
{
    private readonly BancoDbContext _db;
    public PixService(BancoDbContext db) => _db = db;

    public async Task<PixResult> EnviarAsync(int contaOrigemId, string chave, decimal valor)
    {
        if (valor <= 0) return new(false, "O valor do PIX deve ser maior que zero.", 0);

        var origem = await _db.Contas.FirstOrDefaultAsync(c => c.Id == contaOrigemId);
        if (origem is null) return new(false, "Conta de origem não encontrada.", 0);
        if (origem.Status != StatusConta.Aprovado) return new(false, "A conta precisa estar aprovada.", origem.Saldo);
        if (origem.Saldo < valor) return new(false, "Saldo insuficiente.", origem.Saldo);

        var destino = await _db.Contas
            .Include(c => c.Cliente)
            .FirstOrDefaultAsync(c => c.Numero == chave || c.Cliente!.Cpf == chave);

        if (destino is null) return new(false, "Chave PIX não localizada no banco.", origem.Saldo);
        if (destino.Id == origem.Id) return new(false, "A conta de destino deve ser diferente da origem.", origem.Saldo);
        if (destino.Status != StatusConta.Aprovado) return new(false, "A conta de destino não está aprovada.", origem.Saldo);

        var pix = await _db.TiposMovimentacao.FirstAsync(t => t.Nome == "PIX");
        origem.Saldo -= valor;
        destino.Saldo += valor;
        _db.Movimentacoes.Add(new Movimentacao
        {
            ContaId = origem.Id,
            TipoMovimentacaoId = pix.Id,
            Valor = -valor,
            Descricao = $"PIX enviado para {chave}"
        });
        _db.Movimentacoes.Add(new Movimentacao
        {
            ContaId = destino.Id,
            TipoMovimentacaoId = pix.Id,
            Valor = valor,
            Descricao = $"PIX recebido de conta {origem.Numero}"
        });
        await _db.SaveChangesAsync();
        return new(true, "PIX enviado com sucesso.", origem.Saldo);
    }
}
