using System;
using System.Windows.Forms;
using Negocio;
using Datos; // Asegúrate de que este namespace contenga la clase Customer

namespace Presentacion
{
    public partial class Form1 : Form
    {
        // Instancia de la capa de negocio
        private NegocioCliente _negocioCliente;

        public Form1()
        {
            InitializeComponent();
            _negocioCliente = new NegocioCliente();

            // Los enlaces manuales a eventos se mantienen para asegurar que funcionen
            btnAgregar.Click += new EventHandler(this.btnAgregar_Click);
            btnEliminar.Click += new EventHandler(this.btnEliminar_Click);
            btnModificar.Click += new EventHandler(this.btnModificar_Click);
            btnBuscar.Click += new EventHandler(this.btnBuscar_Click);
            btnLimpiar.Click += new EventHandler(this.btnLimpiar_Click);
            btnActualizarLista.Click += new EventHandler(this.btnActualizarLista_Click);
        }

        // --------------------------------------------------------------------------------
        // MÉTODOS DE INICIALIZACIÓN Y AYUDA
        // --------------------------------------------------------------------------------

        /// <summary>
        /// Se ejecuta al cargar el formulario (método Form1_Load_1 definido en el Designer)
        /// </summary>
        private void Form1_Load_1(object sender, EventArgs e)
        {
            CargarListaClientes();
        }

        /// <summary>
        /// Carga todos los clientes de la capa de negocio al ListBox.
        /// </summary>
        // En Form1.cs

        // En Form1.cs

        // En Form1.cs

        private void CargarListaClientes()
        {
            try
            {
                listClientes.DataSource = null;
                // Llama a Negocio, el cual ahora lanzará una excepción clara si falla
                listClientes.DataSource = _negocioCliente.obtenerTodos();

                // ... (El resto del código de DisplayMember/ValueMember)
            }
            catch (Exception ex)
            {
                // 🚨 Esto debe mostrar el error "NEGOCIO ERROR..."
                MessageBox.Show("Error de Conexión a la Base de Datos. Detalles: " + ex.Message,
                                "Error Crítico (Capa de Negocio)",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Limpia todos los TextBox del formulario.
        /// </summary>
        private void LimpiarCampos()
        {
            txtIdCliente.Clear();
            txtEmpresa.Clear();
            txtContacto.Clear();
            txtCargo.Clear();
            txtDireccion.Clear();
            txtCiudad.Clear();
            txtRegion.Clear();
            txtCodigoPostal.Clear();
            txtPais.Clear();
            txtTelefono.Clear();
            txtFax.Clear();

            listClientes.ClearSelected(); // Deseleccionar cualquier elemento
            txtIdCliente.Focus();
        }

        /// <summary>
        /// Obtiene los datos de los TextBox y los mapea a un objeto Customer.
        /// </summary>
        private Customer ObtenerClienteDesdeFormulario()
        {
            return new Customer
            {
                CustomerID = txtIdCliente.Text.Trim().ToUpper(), // Usamos ToUpper para IDs Northwind
                CompanyName = txtEmpresa.Text.Trim(),
                ContactName = txtContacto.Text.Trim(),
                ContactTitle = txtCargo.Text.Trim(),
                Address = txtDireccion.Text.Trim(),
                City = txtCiudad.Text.Trim(),
                Region = txtRegion.Text.Trim(),
                PostalCode = txtCodigoPostal.Text.Trim(),
                Country = txtPais.Text.Trim(),
                Phone = txtTelefono.Text.Trim(),
                Fax = txtFax.Text.Trim()
            };
        }

        // --------------------------------------------------------------------------------
        // MANEJADORES DE EVENTOS DEL FORMULARIO
        // --------------------------------------------------------------------------------

        /// <summary>
        /// Evento que rellena los TextBox al seleccionar un cliente del ListBox.
        /// </summary>
        private void listClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Verifica que haya un elemento seleccionado y que sea del tipo Customer
            if (listClientes.SelectedItem is Customer clienteSeleccionado)
            {
                // Rellenar los campos
                txtIdCliente.Text = clienteSeleccionado.CustomerID;
                txtEmpresa.Text = clienteSeleccionado.CompanyName;
                txtContacto.Text = clienteSeleccionado.ContactName;
                txtCargo.Text = clienteSeleccionado.ContactTitle;
                txtDireccion.Text = clienteSeleccionado.Address;
                txtCiudad.Text = clienteSeleccionado.City;
                txtRegion.Text = clienteSeleccionado.Region;
                txtCodigoPostal.Text = clienteSeleccionado.PostalCode;
                txtPais.Text = clienteSeleccionado.Country;
                txtTelefono.Text = clienteSeleccionado.Phone;
                txtFax.Text = clienteSeleccionado.Fax;
            }
        }

        // MÉTODOS REQUERIDOS POR EL DESIGNER AUNQUE NO TENGAN LÓGICA
        private void txtRegion_TextChanged(object sender, EventArgs e)
        {
            // Dejar vacío
        }

        /// <summary>
        /// CORRECCIÓN CS1061: Este método es requerido por Form1.Designer.cs (línea 279)
        /// </summary>
        private void txtIdCliente_TextChanged(object sender, EventArgs e)
        {
            // Dejar vacío
        }

        // --------------------------------------------------------------------------------
        // MANEJADORES DE BOTONES (CRUD)
        // --------------------------------------------------------------------------------

        /// <summary>
        /// Botón AGREGAR ✨: Inserta un nuevo cliente en la base de datos.
        /// </summary>
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                Customer nuevoCliente = ObtenerClienteDesdeFormulario();
                string mensaje;

                // Validación básica
                if (string.IsNullOrWhiteSpace(nuevoCliente.CustomerID) || string.IsNullOrWhiteSpace(nuevoCliente.CompanyName))
                {
                    MessageBox.Show("El ID del Cliente y el Nombre de la Empresa son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // La firma de insertar debe ser: bool insertar(Customer cliente, out string mensaje)
                bool exito = _negocioCliente.insertar(nuevoCliente, out mensaje);

                MessageBox.Show(mensaje, "Resultado (Agregar)", MessageBoxButtons.OK, exito ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                if (exito)
                {
                    LimpiarCampos();
                    CargarListaClientes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la operación de Agregar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Botón MODIFICAR ✏️: Actualiza los datos de un cliente existente.
        /// </summary>
        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                Customer clienteModificado = ObtenerClienteDesdeFormulario();
                string mensaje;

                // Validación básica
                if (string.IsNullOrWhiteSpace(clienteModificado.CustomerID))
                {
                    MessageBox.Show("El ID del Cliente es obligatorio para modificar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // La firma de actualizar debe ser: bool actualizar(Customer cliente, out string mensaje)
                bool exito = _negocioCliente.actualizar(clienteModificado, out mensaje);

                MessageBox.Show(mensaje, "Resultado (Modificar)", MessageBoxButtons.OK, exito ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                if (exito)
                {
                    CargarListaClientes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la operación de Modificar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Botón ELIMINAR ❌: Elimina un cliente por su ID.
        /// </summary>
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string clienteId = txtIdCliente.Text.Trim(); // ID para el mensaje
            string clienteIdUpper = clienteId.ToUpper(); // ID consistente para la capa de negocio

            if (string.IsNullOrEmpty(clienteId))
            {
                MessageBox.Show("Por favor, ingrese el ID del cliente a eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dialogResult = MessageBox.Show($"¿Está seguro que desea eliminar el cliente con ID: {clienteIdUpper}?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    string mensaje;
                    // La firma de eliminar debe ser: bool eliminar(string customerId, out string mensaje)
                    bool exito = _negocioCliente.eliminar(clienteIdUpper, out mensaje);

                    MessageBox.Show(mensaje, "Resultado (Eliminar)", MessageBoxButtons.OK, exito ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                    if (exito)
                    {
                        LimpiarCampos();
                        CargarListaClientes();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en la operación de Eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Botón BUSCAR 🔍: Obtiene un cliente por su ID y rellena los campos.
        /// </summary>
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string clienteId = txtIdCliente.Text.Trim(); // ID para el mensaje/campo
            string clienteIdUpper = clienteId.ToUpper(); // ID consistente para la capa de negocio

            if (string.IsNullOrEmpty(clienteId))
            {
                MessageBox.Show("Por favor, ingrese el ID del cliente a buscar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // La firma de obtenerPorId debe ser: Customer obtenerPorId(string customerId)
                Customer clienteEncontrado = _negocioCliente.obtenerPorId(clienteIdUpper);

                if (clienteEncontrado != null)
                {
                    // Rellenar los campos con los datos del cliente encontrado
                    txtIdCliente.Text = clienteEncontrado.CustomerID;
                    txtEmpresa.Text = clienteEncontrado.CompanyName;
                    txtContacto.Text = clienteEncontrado.ContactName;
                    txtCargo.Text = clienteEncontrado.ContactTitle;
                    txtDireccion.Text = clienteEncontrado.Address;
                    txtCiudad.Text = clienteEncontrado.City;
                    txtRegion.Text = clienteEncontrado.Region;
                    txtCodigoPostal.Text = clienteEncontrado.PostalCode;
                    txtPais.Text = clienteEncontrado.Country;
                    txtTelefono.Text = clienteEncontrado.Phone;
                    txtFax.Text = clienteEncontrado.Fax;

                    MessageBox.Show("Cliente encontrado exitosamente.", "Búsqueda Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"No se encontró ningún cliente con el ID: {clienteIdUpper}", "Búsqueda Fallida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LimpiarCampos();
                    txtIdCliente.Text = clienteId; // Mantener el ID buscado
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la operación de Búsqueda: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Botón LIMPIAR 🗑️: Llama a la función auxiliar para limpiar los campos.
        /// </summary>
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        /// <summary>
        /// Botón ACTUALIZAR LISTA 🔄: Vuelve a cargar la lista completa.
        /// </summary>
        // En Form1.cs (Método del botón Actualizar)

        private void btnActualizarLista_Click(object sender, EventArgs e)
        {
            CargarListaClientes(); // Llama al método que ahora tiene el try-catch
            MessageBox.Show("Lista de clientes actualizada.", "Actualización", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}