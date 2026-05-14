// Proyecto: Negocio
// Archivo: NegocioCliente.cs

using Datos; // Para acceder a DataCliente y Customer
using System;
using System.Collections.Generic;
using System.Linq;

namespace Negocio
{
    public class NegocioCliente
    {
        // 1. Campo de la Capa de Datos
        private DataCliente _dataCliente;

        // 2. Constructor
        public NegocioCliente()
        {
            _dataCliente = new DataCliente();
        }

        // ------------------------------------------------------------------
        // MÉTODOS DE LECTURA (Resuelve CS1061 en Form1.cs: obtenerTodos)
        // ------------------------------------------------------------------

        // Firma requerida por Form1.cs para cargar la lista.
        public List<Customer> obtenerTodos()
        {
            try
            {
                // Llama al método de la DAL y retorna el resultado
                return _dataCliente.obtenerTodosLosClientes();
            }
            catch (Exception ex)
            {
                // Atrapa el error de la DAL y lanza una excepción clara para que Form1 la muestre.
                throw new Exception("NEGOCIO ERROR: No se pudieron obtener los clientes. (Verifique la cadena de conexión)", ex);
            }
        }

        // Firma requerida por Form1.cs para buscar. (Resuelve CS1061: obtenerPorId)
        public Customer obtenerPorId(string customerId)
        {
            try
            {
                // Llama al método de la DAL
                return _dataCliente.BuscarClientePorId(customerId);
            }
            catch (Exception ex)
            {
                // Nota: Aquí podrías querer relanzar la excepción o devolver null
                throw new Exception($"NEGOCIO ERROR: No se pudo buscar el cliente con ID {customerId}.", ex);
            }
        }

        // ------------------------------------------------------------------
        // MÉTODOS DE ESCRITURA (Resuelve CS1501 en Form1.cs: insertar, actualizar, eliminar)
        // ------------------------------------------------------------------

        // Firma para insertar (2 argumentos: Customer y out string)
        public bool insertar(Customer cliente, out string mensaje)
        {
            // Lógica de validación
            if (string.IsNullOrEmpty(cliente.CustomerID) || string.IsNullOrEmpty(cliente.CompanyName))
            {
                mensaje = "Error: El ID y el nombre de la empresa son obligatorios.";
                return false;
            }

            try
            {
                if (_dataCliente.insertarCustomer(cliente))
                {
                    mensaje = $"Cliente '{cliente.CompanyName}' agregado exitosamente.";
                    return true;
                }
                else
                {
                    mensaje = "Error: El cliente ya existe o la base de datos rechazó la inserción.";
                    return false;
                }
            }
            catch (Exception ex)
            {
                mensaje = "Excepción en el negocio (insertar): " + ex.Message;
                return false;
            }
        }

        // Firma para actualizar (2 argumentos: Customer y out string)
        public bool actualizar(Customer cliente, out string mensaje)
        {
            if (string.IsNullOrEmpty(cliente.CustomerID))
            {
                mensaje = "Error: Se necesita un ID de cliente para actualizar.";
                return false;
            }

            try
            {
                if (_dataCliente.actualizarCustomer(cliente))
                {
                    mensaje = $"Cliente con ID '{cliente.CustomerID}' modificado exitosamente.";
                    return true;
                }
                else
                {
                    mensaje = "Error al actualizar el cliente. Puede que no exista.";
                    return false;
                }
            }
            catch (Exception ex)
            {
                mensaje = "Excepción en el negocio (actualizar): " + ex.Message;
                return false;
            }
        }

        // Firma para eliminar (2 argumentos: string ID y out string)
        public bool eliminar(string customerId, out string mensaje)
        {
            if (string.IsNullOrEmpty(customerId))
            {
                mensaje = "Error: Se necesita un ID de cliente para eliminar.";
                return false;
            }

            try
            {
                if (_dataCliente.eliminarCustomer(customerId))
                {
                    mensaje = $"Cliente con ID '{customerId}' eliminado exitosamente.";
                    return true;
                }
                else
                {
                    mensaje = "Error al eliminar el cliente. Puede que no se encontrara.";
                    return false;
                }
            }
            catch (Exception ex)
            {
                mensaje = "Excepción en el negocio (eliminar): " + ex.Message;
                return false;
            }
        }
    }
}