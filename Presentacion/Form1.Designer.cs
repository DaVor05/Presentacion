namespace Presentacion
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelTitulo = new System.Windows.Forms.Label();
            this.groupBoxDatosCliente = new System.Windows.Forms.GroupBox();
            this.txtFax = new System.Windows.Forms.TextBox();
            this.labelFax = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.labelTelefono = new System.Windows.Forms.Label();
            this.txtPais = new System.Windows.Forms.TextBox();
            this.labelPais = new System.Windows.Forms.Label();
            this.txtCodigoPostal = new System.Windows.Forms.TextBox();
            this.labelCodigoPostal = new System.Windows.Forms.Label();
            this.txtRegion = new System.Windows.Forms.TextBox();
            this.labelRegion = new System.Windows.Forms.Label();
            this.txtCiudad = new System.Windows.Forms.TextBox();
            this.labelCiudad = new System.Windows.Forms.Label();
            this.txtDireccion = new System.Windows.Forms.TextBox();
            this.labelDireccion = new System.Windows.Forms.Label();
            this.txtCargo = new System.Windows.Forms.TextBox();
            this.labelCargo = new System.Windows.Forms.Label();
            this.txtContacto = new System.Windows.Forms.TextBox();
            this.labelContacto = new System.Windows.Forms.Label();
            this.txtEmpresa = new System.Windows.Forms.TextBox();
            this.labelEmpresa = new System.Windows.Forms.Label();
            this.txtIdCliente = new System.Windows.Forms.TextBox();
            this.labelIdCliente = new System.Windows.Forms.Label();
            this.groupBoxAcciones = new System.Windows.Forms.GroupBox();
            this.btnActualizarLista = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.listClientes = new System.Windows.Forms.ListBox();
            this.groupBoxDatosCliente.SuspendLayout();
            this.groupBoxAcciones.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelTitulo
            // 
            this.labelTitulo.AutoSize = true;
            this.labelTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(64)))), ((int)(((byte)(83)))));
            this.labelTitulo.Location = new System.Drawing.Point(12, 9);
            this.labelTitulo.Name = "labelTitulo";
            this.labelTitulo.Size = new System.Drawing.Size(386, 41);
            this.labelTitulo.TabIndex = 0;
            this.labelTitulo.Text = "GESTIÓN DE CLIENTES 🌎";
            // 
            // groupBoxDatosCliente
            // 
            this.groupBoxDatosCliente.Controls.Add(this.txtFax);
            this.groupBoxDatosCliente.Controls.Add(this.labelFax);
            this.groupBoxDatosCliente.Controls.Add(this.txtTelefono);
            this.groupBoxDatosCliente.Controls.Add(this.labelTelefono);
            this.groupBoxDatosCliente.Controls.Add(this.txtPais);
            this.groupBoxDatosCliente.Controls.Add(this.labelPais);
            this.groupBoxDatosCliente.Controls.Add(this.txtCodigoPostal);
            this.groupBoxDatosCliente.Controls.Add(this.labelCodigoPostal);
            this.groupBoxDatosCliente.Controls.Add(this.txtRegion);
            this.groupBoxDatosCliente.Controls.Add(this.labelRegion);
            this.groupBoxDatosCliente.Controls.Add(this.txtCiudad);
            this.groupBoxDatosCliente.Controls.Add(this.labelCiudad);
            this.groupBoxDatosCliente.Controls.Add(this.txtDireccion);
            this.groupBoxDatosCliente.Controls.Add(this.labelDireccion);
            this.groupBoxDatosCliente.Controls.Add(this.txtCargo);
            this.groupBoxDatosCliente.Controls.Add(this.labelCargo);
            this.groupBoxDatosCliente.Controls.Add(this.txtContacto);
            this.groupBoxDatosCliente.Controls.Add(this.labelContacto);
            this.groupBoxDatosCliente.Controls.Add(this.txtEmpresa);
            this.groupBoxDatosCliente.Controls.Add(this.labelEmpresa);
            this.groupBoxDatosCliente.Controls.Add(this.txtIdCliente);
            this.groupBoxDatosCliente.Controls.Add(this.labelIdCliente);
            this.groupBoxDatosCliente.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxDatosCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(64)))), ((int)(((byte)(83)))));
            this.groupBoxDatosCliente.Location = new System.Drawing.Point(12, 62);
            this.groupBoxDatosCliente.Name = "groupBoxDatosCliente";
            this.groupBoxDatosCliente.Size = new System.Drawing.Size(776, 251);
            this.groupBoxDatosCliente.TabIndex = 1;
            this.groupBoxDatosCliente.TabStop = false;
            this.groupBoxDatosCliente.Text = "Datos del Cliente";
            // 
            // txtFax
            // 
            this.txtFax.Location = new System.Drawing.Point(492, 214);
            this.txtFax.Name = "txtFax";
            this.txtFax.Size = new System.Drawing.Size(225, 29);
            this.txtFax.TabIndex = 11;
            // 
            // labelFax
            // 
            this.labelFax.AutoSize = true;
            this.labelFax.Location = new System.Drawing.Point(365, 214);
            this.labelFax.Name = "labelFax";
            this.labelFax.Size = new System.Drawing.Size(38, 23);
            this.labelFax.TabIndex = 21;
            this.labelFax.Text = "Fax:";
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(492, 177);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(225, 29);
            this.txtTelefono.TabIndex = 10;
            // 
            // labelTelefono
            // 
            this.labelTelefono.AutoSize = true;
            this.labelTelefono.Location = new System.Drawing.Point(365, 180);
            this.labelTelefono.Name = "labelTelefono";
            this.labelTelefono.Size = new System.Drawing.Size(78, 23);
            this.labelTelefono.TabIndex = 19;
            this.labelTelefono.Text = "Teléfono:";
            // 
            // txtPais
            // 
            this.txtPais.Location = new System.Drawing.Point(492, 141);
            this.txtPais.Name = "txtPais";
            this.txtPais.Size = new System.Drawing.Size(225, 29);
            this.txtPais.TabIndex = 9;
            // 
            // labelPais
            // 
            this.labelPais.AutoSize = true;
            this.labelPais.Location = new System.Drawing.Point(365, 147);
            this.labelPais.Name = "labelPais";
            this.labelPais.Size = new System.Drawing.Size(43, 23);
            this.labelPais.TabIndex = 17;
            this.labelPais.Text = "País:";
            // 
            // txtCodigoPostal
            // 
            this.txtCodigoPostal.Location = new System.Drawing.Point(492, 106);
            this.txtCodigoPostal.Name = "txtCodigoPostal";
            this.txtCodigoPostal.Size = new System.Drawing.Size(225, 29);
            this.txtCodigoPostal.TabIndex = 8;
            // 
            // labelCodigoPostal
            // 
            this.labelCodigoPostal.AutoSize = true;
            this.labelCodigoPostal.Location = new System.Drawing.Point(365, 112);
            this.labelCodigoPostal.Name = "labelCodigoPostal";
            this.labelCodigoPostal.Size = new System.Drawing.Size(119, 23);
            this.labelCodigoPostal.TabIndex = 15;
            this.labelCodigoPostal.Text = "Código Postal:";
            // 
            // txtRegion
            // 
            this.txtRegion.Location = new System.Drawing.Point(492, 71);
            this.txtRegion.Name = "txtRegion";
            this.txtRegion.Size = new System.Drawing.Size(225, 29);
            this.txtRegion.TabIndex = 7;
            this.txtRegion.TextChanged += new System.EventHandler(this.txtRegion_TextChanged);
            // 
            // labelRegion
            // 
            this.labelRegion.AutoSize = true;
            this.labelRegion.Location = new System.Drawing.Point(365, 77);
            this.labelRegion.Name = "labelRegion";
            this.labelRegion.Size = new System.Drawing.Size(67, 23);
            this.labelRegion.TabIndex = 13;
            this.labelRegion.Text = "Región:";
            // 
            // txtCiudad
            // 
            this.txtCiudad.Location = new System.Drawing.Point(108, 212);
            this.txtCiudad.Name = "txtCiudad";
            this.txtCiudad.Size = new System.Drawing.Size(225, 29);
            this.txtCiudad.TabIndex = 6;
            // 
            // labelCiudad
            // 
            this.labelCiudad.AutoSize = true;
            this.labelCiudad.Location = new System.Drawing.Point(13, 214);
            this.labelCiudad.Name = "labelCiudad";
            this.labelCiudad.Size = new System.Drawing.Size(68, 23);
            this.labelCiudad.TabIndex = 11;
            this.labelCiudad.Text = "Ciudad:";
            // 
            // txtDireccion
            // 
            this.txtDireccion.Location = new System.Drawing.Point(108, 178);
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.Size = new System.Drawing.Size(225, 29);
            this.txtDireccion.TabIndex = 5;
            // 
            // labelDireccion
            // 
            this.labelDireccion.AutoSize = true;
            this.labelDireccion.Location = new System.Drawing.Point(13, 180);
            this.labelDireccion.Name = "labelDireccion";
            this.labelDireccion.Size = new System.Drawing.Size(85, 23);
            this.labelDireccion.TabIndex = 9;
            this.labelDireccion.Text = "Dirección:";
            // 
            // txtCargo
            // 
            this.txtCargo.Location = new System.Drawing.Point(108, 143);
            this.txtCargo.Name = "txtCargo";
            this.txtCargo.Size = new System.Drawing.Size(225, 29);
            this.txtCargo.TabIndex = 4;
            // 
            // labelCargo
            // 
            this.labelCargo.AutoSize = true;
            this.labelCargo.Location = new System.Drawing.Point(13, 147);
            this.labelCargo.Name = "labelCargo";
            this.labelCargo.Size = new System.Drawing.Size(60, 23);
            this.labelCargo.TabIndex = 7;
            this.labelCargo.Text = "Cargo:";
            // 
            // txtContacto
            // 
            this.txtContacto.Location = new System.Drawing.Point(108, 108);
            this.txtContacto.Name = "txtContacto";
            this.txtContacto.Size = new System.Drawing.Size(225, 29);
            this.txtContacto.TabIndex = 3;
            // 
            // labelContacto
            // 
            this.labelContacto.AutoSize = true;
            this.labelContacto.Location = new System.Drawing.Point(13, 115);
            this.labelContacto.Name = "labelContacto";
            this.labelContacto.Size = new System.Drawing.Size(84, 23);
            this.labelContacto.TabIndex = 5;
            this.labelContacto.Text = "Contacto:";
            // 
            // txtEmpresa
            // 
            this.txtEmpresa.Location = new System.Drawing.Point(108, 73);
            this.txtEmpresa.Name = "txtEmpresa";
            this.txtEmpresa.Size = new System.Drawing.Size(225, 29);
            this.txtEmpresa.TabIndex = 2;
            // 
            // labelEmpresa
            // 
            this.labelEmpresa.AutoSize = true;
            this.labelEmpresa.Location = new System.Drawing.Point(13, 78);
            this.labelEmpresa.Name = "labelEmpresa";
            this.labelEmpresa.Size = new System.Drawing.Size(79, 23);
            this.labelEmpresa.TabIndex = 3;
            this.labelEmpresa.Text = "Empresa:";
            // 
            // txtIdCliente
            // 
            this.txtIdCliente.Location = new System.Drawing.Point(108, 38);
            this.txtIdCliente.MaxLength = 5;
            this.txtIdCliente.Name = "txtIdCliente";
            this.txtIdCliente.Size = new System.Drawing.Size(100, 29);
            this.txtIdCliente.TabIndex = 1;
            this.txtIdCliente.TextChanged += new System.EventHandler(this.txtIdCliente_TextChanged);
            // 
            // labelIdCliente
            // 
            this.labelIdCliente.AutoSize = true;
            this.labelIdCliente.Location = new System.Drawing.Point(13, 41);
            this.labelIdCliente.Name = "labelIdCliente";
            this.labelIdCliente.Size = new System.Drawing.Size(89, 23);
            this.labelIdCliente.TabIndex = 1;
            this.labelIdCliente.Text = "ID Cliente:";
            // 
            // groupBoxAcciones
            // 
            this.groupBoxAcciones.Controls.Add(this.btnActualizarLista);
            this.groupBoxAcciones.Controls.Add(this.btnLimpiar);
            this.groupBoxAcciones.Controls.Add(this.btnModificar);
            this.groupBoxAcciones.Controls.Add(this.btnBuscar);
            this.groupBoxAcciones.Controls.Add(this.btnEliminar);
            this.groupBoxAcciones.Controls.Add(this.btnAgregar);
            this.groupBoxAcciones.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxAcciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(64)))), ((int)(((byte)(83)))));
            this.groupBoxAcciones.Location = new System.Drawing.Point(29, 319);
            this.groupBoxAcciones.Name = "groupBoxAcciones";
            this.groupBoxAcciones.Size = new System.Drawing.Size(742, 76);
            this.groupBoxAcciones.TabIndex = 2;
            this.groupBoxAcciones.TabStop = false;
            this.groupBoxAcciones.Text = "Acciones";
            // 
            // btnActualizarLista
            // 
            this.btnActualizarLista.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(64)))), ((int)(((byte)(83)))));
            this.btnActualizarLista.FlatAppearance.BorderSize = 0;
            this.btnActualizarLista.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizarLista.ForeColor = System.Drawing.Color.White;
            this.btnActualizarLista.Location = new System.Drawing.Point(604, 28);
            this.btnActualizarLista.Name = "btnActualizarLista";
            this.btnActualizarLista.Size = new System.Drawing.Size(120, 34);
            this.btnActualizarLista.TabIndex = 17;
            this.btnActualizarLista.Text = "Actualizar Lista 🔄";
            this.btnActualizarLista.UseVisualStyleBackColor = false;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(64)))), ((int)(((byte)(83)))));
            this.btnLimpiar.FlatAppearance.BorderSize = 0;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.ForeColor = System.Drawing.Color.White;
            this.btnLimpiar.Location = new System.Drawing.Point(483, 28);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(99, 34);
            this.btnLimpiar.TabIndex = 16;
            this.btnLimpiar.Text = "Limpiar 🗑️";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnModificar
            // 
            this.btnModificar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(64)))), ((int)(((byte)(83)))));
            this.btnModificar.FlatAppearance.BorderSize = 0;
            this.btnModificar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModificar.ForeColor = System.Drawing.Color.White;
            this.btnModificar.Location = new System.Drawing.Point(364, 28);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(96, 34);
            this.btnModificar.TabIndex = 15;
            this.btnModificar.Text = "Modificar ✏️";
            this.btnModificar.UseVisualStyleBackColor = false;
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(64)))), ((int)(((byte)(83)))));
            this.btnBuscar.FlatAppearance.BorderSize = 0;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.ForeColor = System.Drawing.Color.White;
            this.btnBuscar.Location = new System.Drawing.Point(262, 28);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(79, 34);
            this.btnBuscar.TabIndex = 14;
            this.btnBuscar.Text = "Buscar 🔍";
            this.btnBuscar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnEliminar.FlatAppearance.BorderSize = 0;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Location = new System.Drawing.Point(134, 28);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(104, 34);
            this.btnEliminar.TabIndex = 13;
            this.btnEliminar.Text = "Eliminar ❌";
            this.btnEliminar.UseVisualStyleBackColor = false;
            // 
            // btnAgregar
            // 
            this.btnAgregar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnAgregar.FlatAppearance.BorderSize = 0;
            this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregar.ForeColor = System.Drawing.Color.White;
            this.btnAgregar.Location = new System.Drawing.Point(12, 28);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(100, 34);
            this.btnAgregar.TabIndex = 12;
            this.btnAgregar.Text = "Agregar ✨";
            this.btnAgregar.UseVisualStyleBackColor = false;
            // 
            // listClientes
            // 
            this.listClientes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listClientes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listClientes.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listClientes.FormattingEnabled = true;
            this.listClientes.ItemHeight = 21;
            this.listClientes.Location = new System.Drawing.Point(12, 410);
            this.listClientes.Name = "listClientes";
            this.listClientes.Size = new System.Drawing.Size(777, 254);
            this.listClientes.TabIndex = 18;
            this.listClientes.SelectedIndexChanged += new System.EventHandler(this.listClientes_SelectedIndexChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(801, 677);
            this.Controls.Add(this.listClientes);
            this.Controls.Add(this.groupBoxAcciones);
            this.Controls.Add(this.groupBoxDatosCliente);
            this.Controls.Add(this.labelTitulo);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Form1";
            this.Text = "Gestión de Clientes Northwind";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            this.groupBoxDatosCliente.ResumeLayout(false);
            this.groupBoxDatosCliente.PerformLayout();
            this.groupBoxAcciones.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelTitulo;
        private System.Windows.Forms.GroupBox groupBoxDatosCliente;
        private System.Windows.Forms.TextBox txtFax;
        private System.Windows.Forms.Label labelFax;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label labelTelefono;
        private System.Windows.Forms.TextBox txtPais;
        private System.Windows.Forms.Label labelPais;
        private System.Windows.Forms.TextBox txtCodigoPostal;
        private System.Windows.Forms.Label labelCodigoPostal;
        private System.Windows.Forms.TextBox txtRegion;
        private System.Windows.Forms.Label labelRegion;
        private System.Windows.Forms.TextBox txtCiudad;
        private System.Windows.Forms.Label labelCiudad;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.Label labelDireccion;
        private System.Windows.Forms.TextBox txtCargo;
        private System.Windows.Forms.Label labelCargo;
        private System.Windows.Forms.TextBox txtContacto;
        private System.Windows.Forms.Label labelContacto;
        private System.Windows.Forms.TextBox txtEmpresa;
        private System.Windows.Forms.Label labelEmpresa;
        private System.Windows.Forms.TextBox txtIdCliente;
        private System.Windows.Forms.Label labelIdCliente;
        private System.Windows.Forms.GroupBox groupBoxAcciones;
        private System.Windows.Forms.Button btnActualizarLista;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.ListBox listClientes;
    }
}