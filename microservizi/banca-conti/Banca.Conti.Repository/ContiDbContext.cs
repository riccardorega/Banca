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
                
                .IsRequired();

            entity.Property(e => e.Nome)
                
                .IsRequired();

            entity.Property(e => e.Cognome)
                
                .IsRequired();

            entity.Property(e => e.Email)
                
                .IsRequired();

            entity.Property(e => e.Telefono)
               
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
                
                .IsRequired();

            entity.Property(e => e.Importo)
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(e => e.CodiceFiscaleCliente)
                
                .IsRequired();
        });

        modelBuilder.Entity<BonificoKafka>().HasKey(s => s.Id);

    }
}
