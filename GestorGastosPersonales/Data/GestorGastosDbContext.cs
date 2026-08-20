using GestorGastosPersonales.Models;
using Microsoft.EntityFrameworkCore;

namespace GestorGastosPersonales.Data
{
    public class GestorGastosDbContext : DbContext
    {
        public GestorGastosDbContext(
            DbContextOptions<GestorGastosDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Cuenta> Cuentas { get; set; }

        public DbSet<Categoria> Categorias { get; set; }

        public DbSet<Movimiento> Movimientos { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email)
                .IsUnique();


            modelBuilder.Entity<Usuario>()
                .HasMany(u => u.Cuentas)
                .WithOne(c => c.Usuario)
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Usuario>()
                .HasMany(u => u.Categorias)
                .WithOne(c => c.Usuario)
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Usuario>()
                .HasMany(u => u.Movimientos)
                .WithOne(m => m.Usuario)
                .HasForeignKey(m => m.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Cuenta>()
                .HasMany(c => c.Movimientos)
                .WithOne(m => m.Cuenta)
                .HasForeignKey(m => m.CuentaId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Categoria>()
                .HasMany(c => c.Movimientos)
                .WithOne(m => m.Categoria)
                .HasForeignKey(m => m.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Movimiento>()
                .Property(m => m.Monto)
                .HasPrecision(18, 2);
          
            modelBuilder.Entity<Cuenta>()
                 .Property(c => c.SaldoInicial)
                 .HasPrecision(18, 2);
        }
    }
}
