using InventoryService.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Data;

public class InventoryDbContext(DbContextOptions<InventoryDbContext> options) : DbContext(options)
{
    public DbSet<Sucursal> Sucursales => Set<Sucursal>();
    public DbSet<Almacen> Almacenes => Set<Almacen>();
    public DbSet<Inventario> Inventarios => Set<Inventario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Sucursal>(entity =>
        {
            entity.ToTable("sucursales");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(s => s.Nombre).HasColumnName("nombre").HasColumnType("varchar(100)").IsRequired();
            entity.Property(s => s.Direccion).HasColumnName("direccion").HasColumnType("varchar(255)").IsRequired();
            entity.Property(s => s.Telefono).HasColumnName("telefono").HasColumnType("varchar(20)").IsRequired();
            entity.Property(s => s.Ciudad).HasColumnName("ciudad").HasColumnType("varchar(100)").IsRequired();

            entity.HasData(new Sucursal
            {
                Id = 1,
                Nombre = "Sucursal Principal",
                Direccion = "Calle Principal 123",
                Telefono = "0000000000",
                Ciudad = "La Paz"
            });
        });

        modelBuilder.Entity<Almacen>(entity =>
        {
            entity.ToTable("almacenes");
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(a => a.Codigo).HasColumnName("codigo").HasMaxLength(100).IsRequired();
            entity.Property(a => a.Nombre).HasColumnName("nombre").HasMaxLength(100).IsRequired();
            entity.Property(a => a.Descripcion).HasColumnName("descripcion");
            entity.Property(a => a.SucursalId).HasColumnName("sucursal_id").IsRequired();

            entity.HasOne(a => a.Sucursal)
                .WithMany(s => s.Almacenes)
                .HasForeignKey(a => a.SucursalId);

            entity.HasData(new Almacen
            {
                Id = 1,
                Codigo = "ALM-001",
                Nombre = "Almacen Principal",
                Descripcion = "Almacen por defecto",
                SucursalId = 1
            });
        });

        modelBuilder.Entity<Inventario>(entity =>
        {
            entity.ToTable("inventarios");
            entity.HasKey(i => i.Id);
            entity.Property(i => i.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(i => i.CantidadActual).HasColumnName("cantidad_actual").IsRequired();
            entity.Property(i => i.FechaActualizacion).HasColumnName("fecha_actualizacion").IsRequired();
            entity.Property(i => i.ProductoId).HasColumnName("producto_id").IsRequired();
            entity.Property(i => i.AlmacenId).HasColumnName("almacen_id").IsRequired();

            entity.HasOne(i => i.Almacen)
                .WithMany(a => a.Inventarios)
                .HasForeignKey(i => i.AlmacenId);

            entity.HasIndex(i => new { i.ProductoId, i.AlmacenId }).IsUnique();
        });
    }
}
