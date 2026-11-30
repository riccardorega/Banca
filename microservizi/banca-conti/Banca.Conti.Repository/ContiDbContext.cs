using Banca.Conti.Repository.Model;
using Microsoft.EntityFrameworkCore;

namespace Banca.Conti.Repository;

public class ContiDbContext : DbContext
{
    public ContiDbContext(DbContextOptions<ContiDbContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clienti => Set<Cliente>();
    public DbSet<Conto> Conti => Set<Conto>();

    public DbSet<BonificoKafka> BonificiKafka { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("Clienti");

            entity.HasKey(e => e.CodiceFiscale);

            entity.Property(e => e.CodiceFiscale)
                .HasMaxLength(16)
                .IsRequired();

            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.Cognome)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(e => e.Telefono)
                .HasMaxLength(30)
                .IsRequired();

            entity.HasMany(e => e.Conti)
                .WithOne(e => e.Cliente)
                .HasForeignKey(e => e.CodiceFiscaleCliente)
                .HasConstraintName("FK_Conti_Clienti")
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Conto>(entity =>
        {
            entity.ToTable("Conti");

            entity.HasKey(e => e.Iban);

            entity.Property(e => e.Iban)
                .HasMaxLength(27)
                .IsRequired();

            entity.Property(e => e.Importo)
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(e => e.CodiceFiscaleCliente)
                .HasMaxLength(16)
                .IsRequired();
        });

        modelBuilder.Entity<BonificoKafka>().HasKey(s => s.Id);

    }
}
