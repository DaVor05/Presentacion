// En el proyecto Datos / NorthwindContext.cs

using System.Data.Entity;

namespace Datos
{
    public class NorthwindContext : DbContext
    {
        // Asegúrate de que esta línea esté presente y busque "NorthwindDB"
        public NorthwindContext() : base("name=NorthwindDB")
        {
        }

        // DbSet que representa la tabla Customers
        public DbSet<Customer> Customers { get; set; }

        // 2. Mapeo Adicional (OnModelCreating): Define la clave primaria.
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Especificamos que CustomerID es la clave primaria
            modelBuilder.Entity<Customer>().HasKey(c => c.CustomerID);

            // Opcional: Especificamos el nombre de la tabla si no es el plural por defecto (Customers)
            modelBuilder.Entity<Customer>().ToTable("Customers");

            base.OnModelCreating(modelBuilder);
        }
    }
}