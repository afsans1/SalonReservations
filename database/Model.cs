using code;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;


public class SalonContext : DbContext
{
    public DbSet<BookedAppointment> BookedAppointment { get; set; }
    public virtual DbSet<Client> Client { get; set; }
    public DbSet<Esthetician> Esthetician { get; set; }
    public virtual DbSet<Resources> Resources { get; set; }
    public virtual DbSet<Esthetician> Esthetician { get; set; }
    public DbSet<Resources> Resources { get; set; }

    string? DBUser = Environment.GetEnvironmentVariable("DATABASE_USER");
    string? DBName = Environment.GetEnvironmentVariable("DATABASE_NAME");
    string? DBPassword = Environment.GetEnvironmentVariable("DATABASE_PASSWORD");
    string? DBPort = Environment.GetEnvironmentVariable("DATABASE_PORT");
    string? DBHost = Environment.GetEnvironmentVariable("DATABASE_HOST");

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql($"Host={DBHost};Port={DBPort};Database={DBName};Username={DBUser};Password={DBPassword}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SalonContext).Assembly);
        modelBuilder.Entity<Esthetician>()
            .HasDiscriminator<string>("EstheticianType")
            .HasValue<LashTech>("LashTech")
            .HasValue<NailTech>("NailTech");

        modelBuilder.Entity<BookedAppointment>()
            .HasOne(b => b.Client)
            .WithMany()
            .HasForeignKey(b => b.ClientId);

        modelBuilder.Entity<BookedAppointment>()
            .HasOne(b => b.Esthetician)
            .WithMany()
            .HasForeignKey(b => b.EstheticianId);
    }
}


public class BookedAppointmentEntityTypeConfiguration : IEntityTypeConfiguration<BookedAppointment>
{
    public void Configure(EntityTypeBuilder<BookedAppointment> builder)
    {
        builder.Property(b => b.Day).IsRequired();
        builder.Property(b => b.Month).IsRequired();
        builder.Property(b => b.Year).IsRequired();
        builder.Property(b => b.Hour).IsRequired();
        builder.Property(b => b.Detail).IsRequired();

        builder
            .HasOne(b => b.Client)
            .WithMany()
            .HasForeignKey(b => b.ClientId);

        builder
            .HasOne(b => b.Esthetician)
            .WithMany()
            .HasForeignKey(b => b.EstheticianId);
    }
}



// public class EstheticianEntityTypeConfiguration : IEntityTypeConfiguration<Esthetician>
// {
//     public void Configure(EntityTypeBuilder<Esthetician> builder)
//     {
//         builder
//             .Property(b => b.FirstName)
//             .IsRequired();
//             .Property(b => b.LastName)
//             .IsRequired();
//             .Property(b => b.BookedAppointment)
//             .IsRequired();
//             .Property(b => b.Username)
//             .IsRequired();
//     }
// }


// public class EstheticianEntityTypeConfiguration : IEntityTypeConfiguration<Esthetician>
// {
//     public void Configure(EntityTypeBuilder<Esthetician> builder)
//     {
//         builder
//             .Property(b => b.FirstName)
//             .IsRequired();
//             .Property(b => b.LastName)
//             .IsRequired();
//             .Property(b => b.Username)
//             .IsRequired();
//             .Property(b => b.Username)
//             .IsRequired();
//     }
// }
