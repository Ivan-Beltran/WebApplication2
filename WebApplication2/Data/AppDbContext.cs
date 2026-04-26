using WebApplication2.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplication2.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions <AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario>Usuarios { get; set; }

        public DbSet<VideoJuego> VideoJuegos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Compra>Compras { get; set; }
        public DbSet<DetalleCompra> DetalleCompra { get; set; }

        public DbSet<Rol> Rol{get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Correo)
                .IsUnique();

            modelBuilder.Entity<Compra>()
                .HasOne(c => c.Usuario)
                .WithMany(u => u.Compra)
                .HasForeignKey(c=>c.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            

        }
    }
}
