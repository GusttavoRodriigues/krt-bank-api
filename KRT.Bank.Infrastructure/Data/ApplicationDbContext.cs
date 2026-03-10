using KRT.Bank.Domain.Entities;
using KRT.Bank.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace KRT.Bank.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Account> Accounts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        var cpfConverter = new ValueConverter<Cpf, string>(
            cpf => cpf.Value,
            value => new Cpf(value)
        );

        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(a => a.Id);

            entity.Property(a => a.FullName)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(a => a.Status)
                .IsRequired()
                .HasConversion<int>();

            entity.Property(a => a.CreatedAt)
                .IsRequired();

            entity.Property(a => a.UpdatedAt);

            entity.Property(a => a.Cpf)
                .HasConversion(cpfConverter)
                .HasColumnName("Cpf")
                .IsRequired()
                .HasMaxLength(11);

            entity.HasIndex(a => a.Cpf)
                .IsUnique();
        });
    }
}