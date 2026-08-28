namespace AtAPI.Models;

public enum StatusConta
{
    EmAnalise,
    Aprovado,
    Reprovado
}


public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}

public class Agencia
{
    public int Id { get; set; }
    public int Numero { get; set; }
    public string Cidade { get; set; } = string.Empty;
    public string SiglaEstado { get; set; } = string.Empty;
    public ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
}

public class Carteira
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal AporteInicial { get; set; } = 1_000_000m;
}

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public int AgenciaId { get; set; }
    public Agencia? Agencia { get; set; }
    public Conta? Conta { get; set; }
}

public class Conta
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public decimal Saldo { get; set; }
    public StatusConta Status { get; set; } = StatusConta.EmAnalise;
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public DateTime CriadaEm { get; set; } = DateTime.UtcNow;
    public ICollection<Movimentacao> Movimentacoes { get; set; } = new List<Movimentacao>();
    public ICollection<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();
}

public class TipoMovimentacao
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public ICollection<Movimentacao> Movimentacoes { get; set; } = new List<Movimentacao>();
}

public class Movimentacao
{
    public int Id { get; set; }
    public decimal Valor { get; set; }
    public DateTime Data { get; set; } = DateTime.UtcNow;
    public string Descricao { get; set; } = string.Empty;
    public int ContaId { get; set; }
    public Conta? Conta { get; set; }
    public int TipoMovimentacaoId { get; set; }
    public TipoMovimentacao? TipoMovimentacao { get; set; }
}

public class Emprestimo
{
    public int Id { get; set; }
    public decimal Valor { get; set; }
    public decimal Juros { get; set; }
    public int NumeroParcelas { get; set; }
    public decimal ValorTotal { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public int ContaId { get; set; }
    public Conta? Conta { get; set; }
    public ICollection<Parcela> Parcelas { get; set; } = new List<Parcela>();
}

public class Parcela
{
    public int Id { get; set; }
    public int Numero { get; set; }
    public decimal Valor { get; set; }
    public DateTime Vencimento { get; set; }
    public bool Paga { get; set; }
    public int EmprestimoId { get; set; }
    public Emprestimo? Emprestimo { get; set; }
}
