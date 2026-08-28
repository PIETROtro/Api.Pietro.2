using AtAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AtAPI.Data;

public class BancoDbContext : DbContext
{
    public BancoDbContext(DbContextOptions<BancoDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Agencia> Agencias => Set<Agencia>();
    public DbSet<Carteira> Carteiras => Set<Carteira>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Conta> Contas => Set<Conta>();
    public DbSet<TipoMovimentacao> TiposMovimentacao => Set<TipoMovimentacao>();
    public DbSet<Movimentacao> Movimentacoes => Set<Movimentacao>();
    public DbSet<Emprestimo> Emprestimos => Set<Emprestimo>();
    public DbSet<Parcela> Parcelas => Set<Parcela>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<Agencia>().HasIndex(x => x.Numero).IsUnique();
        modelBuilder.Entity<Cliente>().HasIndex(x => x.Cpf).IsUnique();
        modelBuilder.Entity<Conta>().HasIndex(x => x.Numero).IsUnique();

        modelBuilder.Entity<Cliente>()
            .HasOne(x => x.Agencia)
            .WithMany(x => x.Clientes)
            .HasForeignKey(x => x.AgenciaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Conta>()
            .HasOne(x => x.Cliente)
            .WithOne(x => x.Conta)
            .HasForeignKey<Conta>(x => x.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Movimentacao>()
            .HasOne(x => x.Conta)
            .WithMany(x => x.Movimentacoes)
            .HasForeignKey(x => x.ContaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Movimentacao>()
            .HasOne(x => x.TipoMovimentacao)
            .WithMany(x => x.Movimentacoes)
            .HasForeignKey(x => x.TipoMovimentacaoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Emprestimo>()
            .HasOne(x => x.Conta)
            .WithMany(x => x.Emprestimos)
            .HasForeignKey(x => x.ContaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Parcela>()
            .HasOne(x => x.Emprestimo)
            .WithMany(x => x.Parcelas)
            .HasForeignKey(x => x.EmprestimoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
