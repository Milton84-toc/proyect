using Microsoft.EntityFrameworkCore;
using SourcingManager.Models;

namespace SourcingManager.Data
{
    public class SourcingDbContext : DbContext
    {
        public SourcingDbContext(DbContextOptions<SourcingDbContext> options)
            : base(options) { }

        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<CategoriaProveedor> CategoriasProveedor { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CategoriaProveedor>().HasData(
                new CategoriaProveedor { Id = 1, Nombre = "Tecnología" },
                new CategoriaProveedor { Id = 2, Nombre = "Materia Prima" },
                new CategoriaProveedor { Id = 3, Nombre = "Logística" }
            );

            modelBuilder.Entity<Proveedor>().HasData(
                new Proveedor
                {
                    Id = 1,
                    Nombre = "TecnoSoluciones SV",
                    RucONit = "0614-010190-101-5",
                    Email = "ventas@tecnosoluciones.sv",
                    Telefono = "2222-3333",
                    Direccion = "San Salvador",
                    CategoriaProveedorId = 1
                },
                new Proveedor
                {
                    Id = 2,
                    Nombre = "Agroinsumos del Pacífico",
                    RucONit = "0511-020288-102-3",
                    Email = "contacto@agropacifico.sv",
                    Telefono = "2444-5566",
                    Direccion = "Santa Ana",
                    CategoriaProveedorId = 2
                },
                new Proveedor
                {
                    Id = 3,
                    Nombre = "TransCarga Express",
                    RucONit = "0210-150375-103-1",
                    Email = "logistica@transcarga.sv",
                    Telefono = "2555-7788",
                    Direccion = "La Libertad",
                    CategoriaProveedorId = 3
                }
            );
        }
    }
}
