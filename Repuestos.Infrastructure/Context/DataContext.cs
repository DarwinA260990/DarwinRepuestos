using Microsoft.EntityFrameworkCore;
using Repuestos.Domain.Entities;

namespace Repuestos.Infrastructure.Context
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options)
            : base(options)
        {
        }

        public DbSet<Marca> Marcas { get; set; }

        public DbSet<Repuesto> Repuestos { get; set; }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetallesVenta { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Cliente>().Property(c => c.Nombre).HasMaxLength(100).IsRequired();
            modelBuilder.Entity<Cliente>().Property(c => c.Documento).HasMaxLength(30).IsRequired();
            modelBuilder.Entity<Cliente>().HasIndex(c => c.Documento).IsUnique();
            modelBuilder.Entity<Cliente>().Property(c => c.Telefono).HasMaxLength(25).IsRequired();
            modelBuilder.Entity<Cliente>().Property(c => c.Direccion).HasMaxLength(250).IsRequired();
            modelBuilder.Entity<Repuesto>().Property<byte[]>("Version").IsRowVersion();
            modelBuilder.Entity<Venta>().Property(v => v.Fecha).HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
            modelBuilder.Entity<Venta>().Property(v => v.Total).HasPrecision(18,2);
            modelBuilder.Entity<Venta>().HasOne(v => v.Cliente).WithMany().HasForeignKey(v => v.ClienteId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Venta>().Property(v => v.ClienteNombre).HasMaxLength(100);
            modelBuilder.Entity<Venta>().Property(v => v.ClienteDocumento).HasMaxLength(30);
            modelBuilder.Entity<Venta>().Property(v => v.ClienteDireccion).HasMaxLength(250);
            modelBuilder.Entity<Venta>().Property(v => v.ClienteTelefono).HasMaxLength(25);
            modelBuilder.Entity<DetalleVenta>().Property(d => d.Precio).HasPrecision(18,2);
            modelBuilder.Entity<DetalleVenta>().Property(d => d.Codigo).HasMaxLength(50);
            modelBuilder.Entity<DetalleVenta>().Property(d => d.Nombre).HasMaxLength(150);
            modelBuilder.Entity<DetalleVenta>().HasOne(d => d.Venta).WithMany(v => v.Detalles).HasForeignKey(d => d.VentaId);
            modelBuilder.Entity<DetalleVenta>().HasOne(d => d.Repuesto).WithMany().HasForeignKey(d => d.RepuestoId).OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Marca>()
                .Property(m => m.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Repuesto>()
                .Property(r => r.Codigo)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Repuesto>()
                .HasIndex(r => r.Codigo)
                .IsUnique();

            modelBuilder.Entity<Repuesto>()
                .Property(r => r.Nombre)
                .IsRequired()
                .HasMaxLength(150);

            modelBuilder.Entity<Repuesto>()
                .Property(r => r.Precio)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Repuesto>()
                .HasOne(r => r.Marca)
                .WithMany(m => m.Repuestos)
                .HasForeignKey(r => r.MarcaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}