// Proyecto: Datos
// Archivo: DataCliente.cs

using System;
using System.Collections.Generic;
using System.Linq;
using Datos; // Asegúrate de que este using apunte a tu modelo Entity Framework (NorthwindContext)

namespace Datos
{
    public class DataCliente
    {
        // Constructor (vacío, ya que Entity Framework maneja la conexión por nombre)
        public DataCliente()
        {
        }

        // Obtiene TODOS los clientes (Método de lectura principal)
        public List<Customer> obtenerTodosLosClientes()
        {
            try
            {
                using (var context = new NorthwindContext())
                {
                    // EF se conecta y retorna todos los clientes como una lista
                    return context.Customers.ToList();
                }
            }
            catch (Exception ex)
            {
                // Captura el error de SQL/EF y lanza una nueva excepción clara a la capa superior (Negocio)
                throw new Exception("DATA ERROR: Falló la conexión o la consulta en la base de datos.", ex);
            }
        }

        // Busca un cliente por su ID
        public Customer BuscarClientePorId(string customerId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(customerId)) return null;

                using (var context = new NorthwindContext())
                {
                    return context.Customers.FirstOrDefault(c => c.CustomerID == customerId);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("DATA ERROR: Falló la búsqueda por ID.", ex);
            }
        }

        // Carga los datos de un cliente (Función auxiliar que ya tenías)
        public bool cargarCustomer(Customer customer)
        {
            // Implementación que ya tenías...
            try
            {
                var c = BuscarClientePorId(customer.CustomerID);
                if (c == null) return false;

                // Copia las propiedades del cliente encontrado al objeto recibido
                customer.CompanyName = c.CompanyName;
                customer.ContactName = c.ContactName;
                customer.ContactTitle = c.ContactTitle;
                customer.Address = c.Address;
                customer.City = c.City;
                customer.Region = c.Region;
                customer.PostalCode = c.PostalCode;
                customer.Country = c.Country;
                customer.Phone = c.Phone;
                customer.Fax = c.Fax;
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Inserta un nuevo cliente en la base de datos
        public bool insertarCustomer(Customer customer)
        {
            // Implementación que ya tenías...
            try
            {
                using (var context = new NorthwindContext())
                {
                    // Validación adicional: evitamos duplicar ID
                    if (context.Customers.Any(c => c.CustomerID == customer.CustomerID)) return false;

                    context.Customers.Add(customer);
                    context.SaveChanges();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        // Elimina un cliente existente por su ID
        public bool eliminarCustomer(string customerId)
        {
            // Implementación que ya tenías...
            try
            {
                using (var context = new NorthwindContext())
                {
                    var cliente = context.Customers.FirstOrDefault(c => c.CustomerID == customerId);

                    if (cliente == null) return false;

                    context.Customers.Remove(cliente);
                    context.SaveChanges();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        // Actualiza la información de un cliente existente
        public bool actualizarCustomer(Customer customer)
        {
            // Implementación que ya tenías...
            try
            {
                using (var context = new NorthwindContext())
                {
                    var c = context.Customers.FirstOrDefault(cli => cli.CustomerID == customer.CustomerID);

                    if (c == null) return false;

                    c.CompanyName = customer.CompanyName;
                    c.ContactName = customer.ContactName;
                    c.ContactTitle = customer.ContactTitle;
                    c.Address = customer.Address;
                    c.City = customer.City;
                    c.Region = customer.Region;
                    c.PostalCode = customer.PostalCode;
                    c.Country = customer.Country;
                    c.Phone = customer.Phone;
                    c.Fax = customer.Fax;

                    context.SaveChanges();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}