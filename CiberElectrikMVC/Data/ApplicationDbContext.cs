using CiberElectrikMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace CiberElectrikMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Marca> Marcas { get; set; }
        public DbSet<Distrito> Distritos { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<TipoDocumento> TiposDocumento { get; set; }
        public DbSet<Sexo> Sexos { get; set; }
        public DbSet<EstadoCivil> EstadosCiviles { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
    }
}
