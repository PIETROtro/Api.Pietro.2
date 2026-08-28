using AtAPI.Models;

namespace AtAPI.Data;

public static class SeedData
{
    public static void Initialize(BancoDbContext db)
    {
        if (db.Agencias.Any()) return;

        var agencias = new[]
        {
            new Agencia { Numero = 10, Cidade = "São Paulo", SiglaEstado = "SP" },
            new Agencia { Numero = 20, Cidade = "Belo Horizonte", SiglaEstado = "MG" },
            new Agencia { Numero = 30, Cidade = "Brasília", SiglaEstado = "DF" }
        };
        db.Agencias.AddRange(agencias);

        var tipos = new[]
        {
            new TipoMovimentacao { Nome = "Depósito" },
            new TipoMovimentacao { Nome = "PIX" },
            new TipoMovimentacao { Nome = "Saque" },
            new TipoMovimentacao { Nome = "Pagamento" },
            new TipoMovimentacao { Nome = "Crédito de empréstimo" }
        };
        db.TiposMovimentacao.AddRange(tipos);

        db.Carteiras.AddRange(
            new Carteira { Nome = "Varejo", AporteInicial = 1_000_000m },
            new Carteira { Nome = "Agro", AporteInicial = 1_000_000m },
            new Carteira { Nome = "Atacado", AporteInicial = 1_000_000m }
        );
        db.SaveChanges();

        var cliente = new Cliente { Nome = "Maria Silva", Cpf = "11122233344", AgenciaId = agencias[0].Id };
        db.Clientes.Add(cliente);
        db.SaveChanges();

        var conta = new Conta
        {
            Numero = "000123-4",
            ClienteId = cliente.Id,
            Saldo = 2500m,
            Status = StatusConta.Aprovado
        };
        db.Contas.Add(conta);
        db.SaveChanges();

        db.Movimentacoes.Add(new Movimentacao
        {
            ContaId = conta.Id,
            TipoMovimentacaoId = tipos[0].Id,
            Valor = 2500m,
            Descricao = "Saldo inicial",
            Data = DateTime.UtcNow
        });
        db.SaveChanges();
    }
}
