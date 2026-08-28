using AtAPI.Data;
using AtAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AtAPI.Services;

public class EmprestimoService
{
    private readonly BancoDbContext _db;
    public EmprestimoService(BancoDbContext db) => _db = db;

    public async Task<Emprestimo> SimularOuContratarAsync(int contaId, decimal valor, decimal jurosPercentual, int parcelas)
    {
        if (valor <= 0) throw new InvalidOperationException("O valor do empréstimo deve ser maior que zero.");
        if (parcelas is < 1 or > 60) throw new InvalidOperationException("O número de parcelas deve estar entre 1 e 60.");
        if (jurosPercentual < 0) throw new InvalidOperationException("Os juros não podem ser negativos.");

        var conta = await _db.Contas.FindAsync(contaId) ?? throw new KeyNotFoundException("Conta não encontrada.");
        if (conta.Status != StatusConta.Aprovado) throw new InvalidOperationException("A conta precisa estar aprovada.");

        // Regra simples para a atividade: juros informados representam percentual total sobre o principal.
        var valorTotal = Math.Round(valor * (1 + jurosPercentual / 100m), 2);
        var valorParcela = Math.Round(valorTotal / parcelas, 2);

        var emprestimo = new Emprestimo
        {
            ContaId = contaId,
            Valor = valor,
            Juros = jurosPercentual,
            NumeroParcelas = parcelas,
            ValorTotal = valorTotal
        };

        for (var i = 1; i <= parcelas; i++)
        {
            var parcelaValor = i == parcelas
                ? valorTotal - (valorParcela * (parcelas - 1))
                : valorParcela;
            emprestimo.Parcelas.Add(new Parcela
            {
                Numero = i,
                Valor = parcelaValor,
                Vencimento = DateTime.UtcNow.Date.AddMonths(i),
                Paga = false
            });
        }

        conta.Saldo += valor;
        var tipo = await _db.TiposMovimentacao.FirstAsync(t => t.Nome == "Crédito de empréstimo");
        conta.Movimentacoes.Add(new Movimentacao
        {
            TipoMovimentacaoId = tipo.Id,
            Valor = valor,
            Descricao = "Crédito de empréstimo"
        });
        _db.Emprestimos.Add(emprestimo);
        await _db.SaveChangesAsync();
        return emprestimo;
    }
}
