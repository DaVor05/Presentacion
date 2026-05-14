// Archivo: Customer.cs (o el nombre que le des a tu clase de entidad)
using System;

namespace Datos
{
    // Clase de Entidad que modela la tabla de Clientes
    public class Customer
    {
        // Las propiedades deben coincidir exactamente con los nombres de los campos en el formulario.
        public string CustomerID { get; set; }
        public string CompanyName { get; set; }
        public string ContactName { get; set; }
        public string ContactTitle { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }

        // Opcional: Esto ayuda a que el ListBox muestre el nombre de la empresa
        public override string ToString()
        {
            return CompanyName;
        }
    }
}