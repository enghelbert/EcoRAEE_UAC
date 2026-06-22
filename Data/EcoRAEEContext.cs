using Microsoft.EntityFrameworkCore;
using EcoRAEE.API.Models;

namespace EcoRAEE.API.Data
{
    public class EcoRAEEContext : DbContext
    {
        public EcoRAEEContext(DbContextOptions<EcoRAEEContext> options)
            : base(options) { }

        public DbSet<Campaña> Campañas { get; set; }
        public DbSet<Participante> Participantes { get; set; }
        public DbSet<MaterialEducativo> MaterialesEducativos { get; set; }
        public DbSet<RecoleccionRAEE> RecoleccionesRAEE { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Participante>()
                .HasOne(p => p.Campaña)
                .WithMany()
                .HasForeignKey(p => p.CampañaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RecoleccionRAEE>()
                .HasOne(r => r.Campaña)
                .WithMany()
                .HasForeignKey(r => r.CampañaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}