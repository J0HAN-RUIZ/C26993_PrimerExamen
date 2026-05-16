using C26993_PrimerExamen.Models;
using Microsoft.EntityFrameworkCore;

namespace C26993_PrimerExamen.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Mesa> Mesas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Mesa>(entity =>
            {
                entity.ToTable("Mesas");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.NumeroMesa).IsRequired();
                entity.Property(e => e.Estado).IsRequired();
                entity.Property(e => e.Capacidad).IsRequired();
                entity.Property(e => e.Seccion).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PrecioPorPersona).HasColumnType("Money");

                // Campos de reserva (opcionales)
                entity.Property(e => e.IdentificacionCliente).IsRequired(false);
                entity.Property(e => e.NombreCliente).IsRequired(false);
                entity.Property(e => e.FechaReserva).IsRequired(false);
                entity.Property(e => e.CantidadComensales).IsRequired(false);
                entity.Property(e => e.DepositoDeGarantia).HasColumnType("Money").IsRequired(false);
            });
        }
    }
}