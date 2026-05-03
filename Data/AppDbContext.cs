using Microsoft.EntityFrameworkCore;
using WorkshopApi.Models;

namespace WorkshopApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Workshop> Workshops { get; set; }
        public DbSet<Colaborador> Colaboradores { get; set; }
        public DbSet<ColaboradorWorkshop> ColaboradorWorkshops { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Define a chave primária composta para a tabela de ligação
            modelBuilder.Entity<ColaboradorWorkshop>()
                .HasKey(cw => new { cw.WorkshopId, cw.ColaboradorId });

            // Configura o relacionamento com Workshop
            modelBuilder.Entity<ColaboradorWorkshop>()
                .HasOne(cw => cw.Workshop)
                .WithMany(w => w.ColaboradorWorkshops)
                .HasForeignKey(cw => cw.WorkshopId);

            // Configura o relacionamento com Colaborador
            modelBuilder.Entity<ColaboradorWorkshop>()
                .HasOne(cw => cw.Colaborador)
                .WithMany(c => c.ColaboradorWorkshops)
                .HasForeignKey(cw => cw.ColaboradorId);
        }
    }
}