using metiers;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace plateforme_e_santé.Data
{
    public class ApplicationContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Ordonnance> Ordonnances { get; set; }
        public DbSet<Medicament> Medicaments { get; set; }
        public DbSet<OrdonnanceMedicament> OrdonnanceMedicaments { get; set; }
        public DbSet<Pharmacien> Pharmaciens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 
            modelBuilder.Entity<Medicament>()
                .Property(m => m.Prix)
                .HasColumnType("decimal(18,2)");
            //date
            // Conversion DateOnly <-> DateTime
            var dateOnlyConverter = new ValueConverter<DateOnly, DateTime>(
                d => d.ToDateTime(TimeOnly.MinValue),
                d => DateOnly.FromDateTime(d)
            );

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(DateOnly))
                    {
                        property.SetValueConverter(dateOnlyConverter);
                    }
                }
            }

        }
    }
    }
