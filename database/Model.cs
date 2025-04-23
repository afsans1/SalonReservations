using code;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;


public class SalonContext : DbContext{
    public DbSet<BookedAppointment> BookedAppointment { get; set; }

    public DbSet<Client> Client { get; set; }
    public DbSet<Esthetician> Esthetician { get; set; }
    public virtual DbSet<Resources> Resources { get; set; }

    string? DBUser=Environment.GetEnvironmentVariable("DATABASE_USER");
    string? DBName=Environment.GetEnvironmentVariable("DATABASE_NAME");
    string? DBPassword=Environment.GetEnvironmentVariable("DATABASE_PASSWORD");
    string? DBPort=Environment.GetEnvironmentVariable("DATABASE_PORT");
    string? DBHost=Environment.GetEnvironmentVariable("DATABASE_HOST");

    public SalonContext()
    {
        var folder = Environment.SpecialFolder.LocalApplicationData;
        var path = Environment.GetFolderPath(folder);
        // var DbPath = System.IO.Path.Join(path, "rabberJackies.db");
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder){
        optionsBuilder.UseNpgsql("Host="+DBHost+";Port="+DBPort+";Database="+DBName+";Username="+DBUser+";Password="+DBPassword);
    }

}

// public class BookedAppointmentEntityTypeConfiguration : IEntityTypeConfiguration<BookedAppointment>
// {
//     public void Configure(EntityTypeBuilder<BookedAppointment> builder)
//     {
//         builder
//             .Property(b => b.Day)
//             .IsRequired();
//             .Property(b => b.Month)
//             .IsRequired();
//             .Property(b => b.Year)
//             .IsRequired();
//             .Property(b => b.Hour)
//             .IsRequired();
//             .Property(b => b.Client)
//             .IsRequired();
//             .Property(b => b.Esthetician)
//             .IsRequired();
//             .Property(b => b.Detail)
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
