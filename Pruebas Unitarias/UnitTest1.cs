// Renombrar UnitTest1.cs a NegocioClienteTests.cs
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Negocio;
using Datos; // Para usar la clase Customer
using System.Collections.Generic;

namespace PruebasUnitarias
{
    [TestClass]
    public class NegocioClienteTests
    {
        // La clase que vamos a probar
        private NegocioCliente _negocio;

        // Un ID único para pruebas de inserción y eliminación
        private const string TEST_ID = "XYZ12";

        // El cliente de prueba a usar
        private Customer _testCustomer;

        // Se ejecuta antes de CADA prueba
        [TestInitialize]
        public void Setup()
        {
            _negocio = new NegocioCliente();

            // Creamos un objeto Customer para usar en inserción/actualización
            _testCustomer = new Customer
            {
                CustomerID = TEST_ID,
                CompanyName = "Empresa de Prueba XYZ",
                ContactName = "Contacto de Prueba",
                Country = "Mexico",
                City = "Cancun"
            };

            // Aseguramos que el cliente de prueba NO exista antes de cada test
            string tempMsg;
            _negocio.eliminar(TEST_ID, out tempMsg);
        }

        // Se ejecuta después de CADA prueba (Limpia la base de datos)
        [TestCleanup]
        public void Teardown()
        {
            // Elimina el cliente de prueba para dejar la base de datos limpia
            string tempMsg;
            _negocio.eliminar(TEST_ID, out tempMsg);
        }

        // ==========================================================
        // PRUEBAS DE LECTURA (R - READ)
        // ==========================================================

        [TestMethod]
        public void ObtenerTodos_DebeRetornarListaNoVacia_ConexionExitosa()
        {
            // ACT
            List<Customer> resultado = _negocio.obtenerTodos();

            // ASSERT
            Assert.IsNotNull(resultado, "El resultado no debe ser nulo.");
            Assert.IsTrue(resultado.Count > 0, "La lista debe contener clientes de Northwind.");
        }

        // ==========================================================
        // PRUEBAS DE INSERCIÓN (C - CREATE)
        // ==========================================================

        [TestMethod]
        public void Insertar_DebeInsertarNuevoCliente_Y_RetornarTrue()
        {
            // ARRANGE: Ya está en Setup: _testCustomer no existe.
            string mensaje;

            // ACT
            bool resultado = _negocio.insertar(_testCustomer, out mensaje);

            // ASSERT
            Assert.IsTrue(resultado, "La inserción debe ser exitosa.");
            Assert.IsFalse(string.IsNullOrEmpty(mensaje), "Debe haber un mensaje de éxito.");

            // VERIFICACIÓN ADICIONAL: Buscar el cliente insertado en la BD
            Customer clienteVerificado = _negocio.obtenerPorId(TEST_ID);
            Assert.IsNotNull(clienteVerificado, "El cliente debe ser encontrado tras la inserción.");
        }

        [TestMethod]
        public void Insertar_DebeFallar_SiClienteYaExiste()
        {
            // ARRANGE: Insertamos el cliente primero
            string mensajeInicial;
            _negocio.insertar(_testCustomer, out mensajeInicial);
            string mensajeSegundoIntento;

            // ACT: Intentamos insertar el mismo cliente otra vez
            bool resultado = _negocio.insertar(_testCustomer, out mensajeSegundoIntento);

            // ASSERT
            Assert.IsFalse(resultado, "El segundo intento de inserción debe fallar.");
            StringAssert.Contains(mensajeSegundoIntento, "ya existe", "El mensaje debe indicar un error de duplicado.");
        }


        // ==========================================================
        // PRUEBAS DE ACTUALIZACIÓN (U - UPDATE)
        // ==========================================================

        [TestMethod]
        public void Actualizar_DebeActualizarNombre_Y_RetornarTrue()
        {
            // ARRANGE: Aseguramos que el cliente exista y preparamos el cambio
            string mensaje;
            _negocio.insertar(_testCustomer, out mensaje);

            string nuevoNombre = "XYZ Empresa Modificada";
            _testCustomer.CompanyName = nuevoNombre;

            // ACT
            bool resultado = _negocio.actualizar(_testCustomer, out mensaje);

            // ASSERT
            Assert.IsTrue(resultado, "La actualización debe ser exitosa.");

            // VERIFICACIÓN ADICIONAL: Comprobar el nuevo nombre
            Customer clienteActualizado = _negocio.obtenerPorId(TEST_ID);
            Assert.AreEqual(nuevoNombre, clienteActualizado.CompanyName, "El nombre de la empresa debe haberse actualizado.");
        }

        // ==========================================================
        // PRUEBAS DE ELIMINACIÓN (D - DELETE)
        // ==========================================================

        [TestMethod]
        public void Eliminar_DebeEliminarCliente_Y_RetornarTrue()
        {
            // ARRANGE: Aseguramos que el cliente exista antes de eliminar
            string mensaje;
            _negocio.insertar(_testCustomer, out mensaje);

            // ACT
            bool resultado = _negocio.eliminar(TEST_ID, out mensaje);

            // ASSERT
            Assert.IsTrue(resultado, "La eliminación debe ser exitosa.");

            // VERIFICACIÓN ADICIONAL: Buscar el cliente eliminado
            Customer clienteEliminado = _negocio.obtenerPorId(TEST_ID);
            Assert.IsNull(clienteEliminado, "El cliente ya no debe existir tras la eliminación.");
        }
    }
}