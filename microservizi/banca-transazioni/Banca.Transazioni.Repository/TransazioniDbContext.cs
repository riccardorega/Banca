using Banca.Transazioni.Repository.Model;
using Microsoft.EntityFrameworkCore;

namespace Banca.Transazioni.Repository;

/// <summary>
/// DbContext Entity Framework Core per il database BancaTransazioniDb.
/// </summary>
public class TransazioniDbContext : DbContext
{
    public TransazioniDbContext(DbContextOptions<TransazioniDbContext> options) : base(options)
    {
    }

    public DbSet<Bonifico> Bonifici => Set<Bonifico>();
    public DbSet<TransactionalOutboxRecord> TransactionalOutbox => Set<TransactionalOutboxRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Bonifico>(entity =>
        {
            entity.ToTable("Bonifici");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .ValueGeneratedNever();

            entity.Property(e => e.IbanOrigine)
                .HasMaxLength(27)
                .IsRequired();

            entity.Property(e => e.IbanDestinazione)
                .HasMaxLength(27)
                .IsRequired();

            entity.Property(e => e.Importo)
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(e => e.Causale)
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(e => e.Stato)
                .HasMaxLength(20)
                .IsRequired();
        });

        modelBuilder.Entity<TransactionalOutboxRecord>(entity =>
        {
            entity.ToTable("TransactionalOutbox");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Tabella)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.RecordId)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.Messaggio)
                .IsRequired();
        });
    }
}
