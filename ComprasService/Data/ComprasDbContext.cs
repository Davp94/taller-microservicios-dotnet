using ComprasService.Models;
using Microsoft.EntityFrameworkCore;

namespace ComprasService.Data;

public class ComprasDbContext(DbContextOptions<ComprasDbContext> options) : DbContext(options)
{
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<Compra> Compras => Set<Compra>();
    public DbSet<DetalleCompra> DetalleCompras => Set<DetalleCompra>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Proveedor>(entity =>
        {
            entity.ToTable("proveedores");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(e => e.RazonSocial).HasColumnName("razon_social").HasMaxLength(255).IsRequired();
            entity.Property(e => e.NroIdentificacion).HasColumnName("nro_identificacion").HasMaxLength(30);
            entity.Property(e => e.Contacto).HasColumnName("contacto").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Telefono).HasColumnName("telefono").HasMaxLength(20).IsRequired();
            entity.Property(e => e.Correo).HasColumnName("correo").HasMaxLength(150);
            entity.Property(e => e.Observaciones).HasColumnName("observaciones");
            entity.Property(e => e.Estado).HasColumnName("estado");

            entity.HasData(new Proveedor
            {
                Id = 1,
                RazonSocial = "Proveedor Demo",
                NroIdentificacion = "00000000",
                Contacto = "Contacto Demo",
                Telefono = "0000000000",
                Correo = "proveedor@demo.com",
                Estado = true
            });
        });

        modelBuilder.Entity<Compra>(entity =>
        {
            entity.ToTable("compras");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(e => e.Codigo).HasColumnName("codigo").HasMaxLength(100).IsRequired();
            entity.HasIndex(e => e.Codigo).IsUnique();
            entity.Property(e => e.Fecha).HasColumnName("fecha").IsRequired();
            entity.Property(e => e.ProveedorId).HasColumnName("proveedor_id").IsRequired();
            entity.Property(e => e.UsuarioId).HasColumnName("user_id").IsRequired();
            entity.Property(e => e.DescuentoTotal).HasColumnName("descuento_total").HasPrecision(12, 2);
            entity.Property(e => e.Estado).HasColumnName("estado").HasMaxLength(50).IsRequired();
            entity.Property(e => e.Detalle).HasColumnName("detalle");
            entity.Property(e => e.Observaciones).HasColumnName("observaciones");

            entity.HasOne(e => e.Proveedor)
                .WithMany(p => p.Compras)
                .HasForeignKey(e => e.ProveedorId);
        });

        modelBuilder.Entity<DetalleCompra>(entity =>
        {
            entity.ToTable("detalle_compra");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(e => e.CompraId).HasColumnName("compra_id").IsRequired();
            entity.Property(e => e.ProductoId).HasColumnName("producto_id").IsRequired();
            entity.Property(e => e.AlmacenId).HasColumnName("almacen_id").IsRequired();
            entity.Property(e => e.Cantidad).HasColumnName("cantidad").IsRequired();
            entity.Property(e => e.PrecioUnitarioCompra).HasColumnName("precio_unitario_compra").HasPrecision(12, 2).IsRequired();
            entity.Property(e => e.Observaciones).HasColumnName("observaciones");

            entity.HasOne(e => e.Compra)
                .WithMany(c => c.DetalleCompras)
                .HasForeignKey(e => e.CompraId);
        });
    }
}
