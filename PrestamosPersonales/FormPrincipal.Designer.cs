namespace PrestamosPersonales
{
    partial class FormPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlTitulo = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.tabPrincipal = new System.Windows.Forms.TabControl();
            this.tabClientes = new System.Windows.Forms.TabPage();
            this.dgvClientes = new System.Windows.Forms.DataGridView();
            this.grpCliente = new System.Windows.Forms.GroupBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblCedula = new System.Windows.Forms.Label();
            this.txtCedula = new System.Windows.Forms.TextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.lblIngreso = new System.Windows.Forms.Label();
            this.nudIngreso = new System.Windows.Forms.NumericUpDown();
            this.btnRegistrarCliente = new System.Windows.Forms.Button();
            this.btnModificarCliente = new System.Windows.Forms.Button();
            this.btnDesactivarCliente = new System.Windows.Forms.Button();
            this.btnReactivarCliente = new System.Windows.Forms.Button();
            this.btnLimpiarCliente = new System.Windows.Forms.Button();
            this.lblAyudaCliente = new System.Windows.Forms.Label();
            this.pnlBusqueda = new System.Windows.Forms.Panel();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnMostrarTodos = new System.Windows.Forms.Button();
            this.tabOtorgar = new System.Windows.Forms.TabPage();
            this.grpOtorgar = new System.Windows.Forms.GroupBox();
            this.lblClientePrestamo = new System.Windows.Forms.Label();
            this.cmbClientePrestamo = new System.Windows.Forms.ComboBox();
            this.lblMonto = new System.Windows.Forms.Label();
            this.nudMonto = new System.Windows.Forms.NumericUpDown();
            this.lblTasa = new System.Windows.Forms.Label();
            this.nudTasa = new System.Windows.Forms.NumericUpDown();
            this.lblCuotas = new System.Windows.Forms.Label();
            this.nudCuotas = new System.Windows.Forms.NumericUpDown();
            this.lblPeriodicidad = new System.Windows.Forms.Label();
            this.cmbPeriodicidad = new System.Windows.Forms.ComboBox();
            this.lblFechaInicio = new System.Windows.Forms.Label();
            this.dtpFechaInicio = new System.Windows.Forms.DateTimePicker();
            this.btnOtorgar = new System.Windows.Forms.Button();
            this.grpReglas = new System.Windows.Forms.GroupBox();
            this.lblReglas = new System.Windows.Forms.Label();
            this.tabPrestamos = new System.Windows.Forms.TabPage();
            this.dgvPrestamos = new System.Windows.Forms.DataGridView();
            this.pnlDetalle = new System.Windows.Forms.Panel();
            this.grpCuotas = new System.Windows.Forms.GroupBox();
            this.dgvCuotas = new System.Windows.Forms.DataGridView();
            this.grpPagos = new System.Windows.Forms.GroupBox();
            this.dgvPagos = new System.Windows.Forms.DataGridView();
            this.pnlFiltro = new System.Windows.Forms.Panel();
            this.lblFiltro = new System.Windows.Forms.Label();
            this.cmbFiltroEstado = new System.Windows.Forms.ComboBox();
            this.btnCancelarPrestamo = new System.Windows.Forms.Button();
            this.tabPagos = new System.Windows.Forms.TabPage();
            this.dgvPrestamosPago = new System.Windows.Forms.DataGridView();
            this.pnlPago = new System.Windows.Forms.Panel();
            this.lblMontoPago = new System.Windows.Forms.Label();
            this.nudMontoPago = new System.Windows.Forms.NumericUpDown();
            this.lblFechaPago = new System.Windows.Forms.Label();
            this.dtpFechaPago = new System.Windows.Forms.DateTimePicker();
            this.btnRegistrarPago = new System.Windows.Forms.Button();
            this.lblPagoAyuda = new System.Windows.Forms.Label();
            this.tabReporte = new System.Windows.Forms.TabPage();
            this.pnlTotales = new System.Windows.Forms.Panel();
            this.lblTotalPorCobrar = new System.Windows.Forms.Label();
            this.lblTotalCobrado = new System.Windows.Forms.Label();
            this.btnActualizarReporte = new System.Windows.Forms.Button();
            this.dgvResumen = new System.Windows.Forms.DataGridView();
            this.pnlTitulo.SuspendLayout();
            this.tabPrincipal.SuspendLayout();
            this.tabClientes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).BeginInit();
            this.grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudIngreso)).BeginInit();
            this.pnlBusqueda.SuspendLayout();
            this.tabOtorgar.SuspendLayout();
            this.grpOtorgar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMonto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTasa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCuotas)).BeginInit();
            this.grpReglas.SuspendLayout();
            this.tabPrestamos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamos)).BeginInit();
            this.pnlDetalle.SuspendLayout();
            this.grpCuotas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCuotas)).BeginInit();
            this.grpPagos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPagos)).BeginInit();
            this.pnlFiltro.SuspendLayout();
            this.tabPagos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamosPago)).BeginInit();
            this.pnlPago.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMontoPago)).BeginInit();
            this.tabReporte.SuspendLayout();
            this.pnlTotales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResumen)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTitulo
            // 
            this.pnlTitulo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(78)))), ((int)(((byte)(121)))));
            this.pnlTitulo.Controls.Add(this.lblTitulo);
            this.pnlTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitulo.Location = new System.Drawing.Point(0, 0);
            this.pnlTitulo.Name = "pnlTitulo";
            this.pnlTitulo.Size = new System.Drawing.Size(1000, 55);
            this.pnlTitulo.TabIndex = 1;
            // 
            // lblTitulo
            // 
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.lblTitulo.Size = new System.Drawing.Size(1000, 55);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "PrestaFácil · Gestión de Préstamos Personales";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabPrincipal
            // 
            this.tabPrincipal.Controls.Add(this.tabClientes);
            this.tabPrincipal.Controls.Add(this.tabOtorgar);
            this.tabPrincipal.Controls.Add(this.tabPrestamos);
            this.tabPrincipal.Controls.Add(this.tabPagos);
            this.tabPrincipal.Controls.Add(this.tabReporte);
            this.tabPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPrincipal.Location = new System.Drawing.Point(0, 55);
            this.tabPrincipal.Name = "tabPrincipal";
            this.tabPrincipal.SelectedIndex = 0;
            this.tabPrincipal.Size = new System.Drawing.Size(1000, 595);
            this.tabPrincipal.TabIndex = 0;
            this.tabPrincipal.SelectedIndexChanged += new System.EventHandler(this.tabPrincipal_SelectedIndexChanged);
            // 
            // tabClientes
            // 
            this.tabClientes.Controls.Add(this.dgvClientes);
            this.tabClientes.Controls.Add(this.grpCliente);
            this.tabClientes.Controls.Add(this.pnlBusqueda);
            this.tabClientes.Location = new System.Drawing.Point(4, 24);
            this.tabClientes.Name = "tabClientes";
            this.tabClientes.Padding = new System.Windows.Forms.Padding(8);
            this.tabClientes.Size = new System.Drawing.Size(992, 567);
            this.tabClientes.TabIndex = 0;
            this.tabClientes.Text = "Clientes";
            this.tabClientes.UseVisualStyleBackColor = true;
            // 
            // dgvClientes
            // 
            this.dgvClientes.AllowUserToAddRows = false;
            this.dgvClientes.AllowUserToDeleteRows = false;
            this.dgvClientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClientes.BackgroundColor = System.Drawing.Color.White;
            this.dgvClientes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvClientes.Location = new System.Drawing.Point(8, 58);
            this.dgvClientes.MultiSelect = false;
            this.dgvClientes.Name = "dgvClientes";
            this.dgvClientes.ReadOnly = true;
            this.dgvClientes.RowHeadersVisible = false;
            this.dgvClientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClientes.Size = new System.Drawing.Size(686, 501);
            this.dgvClientes.TabIndex = 1;
            this.dgvClientes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvClientes_CellClick);
            // 
            // grpCliente
            // 
            this.grpCliente.Controls.Add(this.lblNombre);
            this.grpCliente.Controls.Add(this.txtNombre);
            this.grpCliente.Controls.Add(this.lblCedula);
            this.grpCliente.Controls.Add(this.txtCedula);
            this.grpCliente.Controls.Add(this.lblTelefono);
            this.grpCliente.Controls.Add(this.txtTelefono);
            this.grpCliente.Controls.Add(this.lblIngreso);
            this.grpCliente.Controls.Add(this.nudIngreso);
            this.grpCliente.Controls.Add(this.btnRegistrarCliente);
            this.grpCliente.Controls.Add(this.btnModificarCliente);
            this.grpCliente.Controls.Add(this.btnDesactivarCliente);
            this.grpCliente.Controls.Add(this.btnReactivarCliente);
            this.grpCliente.Controls.Add(this.btnLimpiarCliente);
            this.grpCliente.Controls.Add(this.lblAyudaCliente);
            this.grpCliente.Dock = System.Windows.Forms.DockStyle.Right;
            this.grpCliente.Location = new System.Drawing.Point(694, 58);
            this.grpCliente.Name = "grpCliente";
            this.grpCliente.Size = new System.Drawing.Size(290, 501);
            this.grpCliente.TabIndex = 0;
            this.grpCliente.TabStop = false;
            this.grpCliente.Text = "Datos del cliente";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(15, 28);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(51, 15);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(15, 46);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(260, 23);
            this.txtNombre.TabIndex = 1;
            // 
            // lblCedula
            // 
            this.lblCedula.AutoSize = true;
            this.lblCedula.Location = new System.Drawing.Point(15, 80);
            this.lblCedula.Name = "lblCedula";
            this.lblCedula.Size = new System.Drawing.Size(114, 15);
            this.lblCedula.TabIndex = 2;
            this.lblCedula.Text = "Cédula (11 dígitos)";
            // 
            // txtCedula
            // 
            this.txtCedula.Location = new System.Drawing.Point(15, 98);
            this.txtCedula.MaxLength = 11;
            this.txtCedula.Name = "txtCedula";
            this.txtCedula.Size = new System.Drawing.Size(260, 23);
            this.txtCedula.TabIndex = 3;
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(15, 132);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(55, 15);
            this.lblTelefono.TabIndex = 4;
            this.lblTelefono.Text = "Teléfono";
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(15, 150);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(260, 23);
            this.txtTelefono.TabIndex = 5;
            // 
            // lblIngreso
            // 
            this.lblIngreso.AutoSize = true;
            this.lblIngreso.Location = new System.Drawing.Point(15, 184);
            this.lblIngreso.Name = "lblIngreso";
            this.lblIngreso.Size = new System.Drawing.Size(92, 15);
            this.lblIngreso.TabIndex = 6;
            this.lblIngreso.Text = "Ingreso mensual";
            // 
            // nudIngreso
            // 
            this.nudIngreso.DecimalPlaces = 2;
            this.nudIngreso.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            this.nudIngreso.Location = new System.Drawing.Point(15, 202);
            this.nudIngreso.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.nudIngreso.Name = "nudIngreso";
            this.nudIngreso.Size = new System.Drawing.Size(260, 23);
            this.nudIngreso.TabIndex = 7;
            this.nudIngreso.ThousandsSeparator = true;
            // 
            // btnRegistrarCliente
            // 
            this.btnRegistrarCliente.BackColor = System.Drawing.Color.SteelBlue;
            this.btnRegistrarCliente.FlatAppearance.BorderSize = 0;
            this.btnRegistrarCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrarCliente.ForeColor = System.Drawing.Color.White;
            this.btnRegistrarCliente.Location = new System.Drawing.Point(15, 250);
            this.btnRegistrarCliente.Name = "btnRegistrarCliente";
            this.btnRegistrarCliente.Size = new System.Drawing.Size(260, 32);
            this.btnRegistrarCliente.TabIndex = 8;
            this.btnRegistrarCliente.Text = "Registrar cliente nuevo";
            this.btnRegistrarCliente.UseVisualStyleBackColor = false;
            this.btnRegistrarCliente.Click += new System.EventHandler(this.btnRegistrarCliente_Click);
            // 
            // btnModificarCliente
            // 
            this.btnModificarCliente.BackColor = System.Drawing.Color.SteelBlue;
            this.btnModificarCliente.FlatAppearance.BorderSize = 0;
            this.btnModificarCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModificarCliente.ForeColor = System.Drawing.Color.White;
            this.btnModificarCliente.Location = new System.Drawing.Point(15, 290);
            this.btnModificarCliente.Name = "btnModificarCliente";
            this.btnModificarCliente.Size = new System.Drawing.Size(260, 32);
            this.btnModificarCliente.TabIndex = 9;
            this.btnModificarCliente.Text = "Modificar cliente seleccionado";
            this.btnModificarCliente.UseVisualStyleBackColor = false;
            this.btnModificarCliente.Click += new System.EventHandler(this.btnModificarCliente_Click);
            // 
            // btnDesactivarCliente
            // 
            this.btnDesactivarCliente.BackColor = System.Drawing.Color.Firebrick;
            this.btnDesactivarCliente.FlatAppearance.BorderSize = 0;
            this.btnDesactivarCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDesactivarCliente.ForeColor = System.Drawing.Color.White;
            this.btnDesactivarCliente.Location = new System.Drawing.Point(15, 330);
            this.btnDesactivarCliente.Name = "btnDesactivarCliente";
            this.btnDesactivarCliente.Size = new System.Drawing.Size(125, 32);
            this.btnDesactivarCliente.TabIndex = 10;
            this.btnDesactivarCliente.Text = "Desactivar";
            this.btnDesactivarCliente.UseVisualStyleBackColor = false;
            this.btnDesactivarCliente.Click += new System.EventHandler(this.btnDesactivarCliente_Click);
            // 
            // btnReactivarCliente
            // 
            this.btnReactivarCliente.BackColor = System.Drawing.Color.SeaGreen;
            this.btnReactivarCliente.FlatAppearance.BorderSize = 0;
            this.btnReactivarCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReactivarCliente.ForeColor = System.Drawing.Color.White;
            this.btnReactivarCliente.Location = new System.Drawing.Point(150, 330);
            this.btnReactivarCliente.Name = "btnReactivarCliente";
            this.btnReactivarCliente.Size = new System.Drawing.Size(125, 32);
            this.btnReactivarCliente.TabIndex = 11;
            this.btnReactivarCliente.Text = "Reactivar";
            this.btnReactivarCliente.UseVisualStyleBackColor = false;
            this.btnReactivarCliente.Click += new System.EventHandler(this.btnReactivarCliente_Click);
            // 
            // btnLimpiarCliente
            // 
            this.btnLimpiarCliente.Location = new System.Drawing.Point(15, 370);
            this.btnLimpiarCliente.Name = "btnLimpiarCliente";
            this.btnLimpiarCliente.Size = new System.Drawing.Size(260, 32);
            this.btnLimpiarCliente.TabIndex = 12;
            this.btnLimpiarCliente.Text = "Limpiar campos";
            this.btnLimpiarCliente.UseVisualStyleBackColor = true;
            this.btnLimpiarCliente.Click += new System.EventHandler(this.btnLimpiarCliente_Click);
            // 
            // lblAyudaCliente
            // 
            this.lblAyudaCliente.ForeColor = System.Drawing.Color.DimGray;
            this.lblAyudaCliente.Location = new System.Drawing.Point(15, 415);
            this.lblAyudaCliente.Name = "lblAyudaCliente";
            this.lblAyudaCliente.Size = new System.Drawing.Size(260, 60);
            this.lblAyudaCliente.TabIndex = 13;
            this.lblAyudaCliente.Text = "Para modificar, desactivar o reactivar un cliente, selecciónelo primero en la tabla.";
            // 
            // pnlBusqueda
            // 
            this.pnlBusqueda.Controls.Add(this.lblBuscar);
            this.pnlBusqueda.Controls.Add(this.txtBuscar);
            this.pnlBusqueda.Controls.Add(this.btnBuscar);
            this.pnlBusqueda.Controls.Add(this.btnMostrarTodos);
            this.pnlBusqueda.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBusqueda.Location = new System.Drawing.Point(8, 8);
            this.pnlBusqueda.Name = "pnlBusqueda";
            this.pnlBusqueda.Size = new System.Drawing.Size(976, 50);
            this.pnlBusqueda.TabIndex = 2;
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(10, 17);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(110, 15);
            this.lblBuscar.TabIndex = 0;
            this.lblBuscar.Text = "Buscar por nombre:";
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(140, 13);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(220, 23);
            this.txtBuscar.TabIndex = 1;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(370, 11);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(90, 28);
            this.btnBuscar.TabIndex = 2;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnMostrarTodos
            // 
            this.btnMostrarTodos.Location = new System.Drawing.Point(470, 11);
            this.btnMostrarTodos.Name = "btnMostrarTodos";
            this.btnMostrarTodos.Size = new System.Drawing.Size(110, 28);
            this.btnMostrarTodos.TabIndex = 3;
            this.btnMostrarTodos.Text = "Mostrar todos";
            this.btnMostrarTodos.UseVisualStyleBackColor = true;
            this.btnMostrarTodos.Click += new System.EventHandler(this.btnMostrarTodos_Click);
            // 
            // tabOtorgar
            // 
            this.tabOtorgar.Controls.Add(this.grpOtorgar);
            this.tabOtorgar.Controls.Add(this.grpReglas);
            this.tabOtorgar.Location = new System.Drawing.Point(4, 24);
            this.tabOtorgar.Name = "tabOtorgar";
            this.tabOtorgar.Padding = new System.Windows.Forms.Padding(8);
            this.tabOtorgar.Size = new System.Drawing.Size(992, 567);
            this.tabOtorgar.TabIndex = 1;
            this.tabOtorgar.Text = "Otorgar préstamo";
            this.tabOtorgar.UseVisualStyleBackColor = true;
            // 
            // grpOtorgar
            // 
            this.grpOtorgar.Controls.Add(this.lblClientePrestamo);
            this.grpOtorgar.Controls.Add(this.cmbClientePrestamo);
            this.grpOtorgar.Controls.Add(this.lblMonto);
            this.grpOtorgar.Controls.Add(this.nudMonto);
            this.grpOtorgar.Controls.Add(this.lblTasa);
            this.grpOtorgar.Controls.Add(this.nudTasa);
            this.grpOtorgar.Controls.Add(this.lblCuotas);
            this.grpOtorgar.Controls.Add(this.nudCuotas);
            this.grpOtorgar.Controls.Add(this.lblPeriodicidad);
            this.grpOtorgar.Controls.Add(this.cmbPeriodicidad);
            this.grpOtorgar.Controls.Add(this.lblFechaInicio);
            this.grpOtorgar.Controls.Add(this.dtpFechaInicio);
            this.grpOtorgar.Controls.Add(this.btnOtorgar);
            this.grpOtorgar.Location = new System.Drawing.Point(20, 20);
            this.grpOtorgar.Name = "grpOtorgar";
            this.grpOtorgar.Size = new System.Drawing.Size(430, 345);
            this.grpOtorgar.TabIndex = 0;
            this.grpOtorgar.TabStop = false;
            this.grpOtorgar.Text = "Datos del préstamo";
            // 
            // lblClientePrestamo
            // 
            this.lblClientePrestamo.AutoSize = true;
            this.lblClientePrestamo.Location = new System.Drawing.Point(20, 38);
            this.lblClientePrestamo.Name = "lblClientePrestamo";
            this.lblClientePrestamo.Size = new System.Drawing.Size(44, 15);
            this.lblClientePrestamo.TabIndex = 0;
            this.lblClientePrestamo.Text = "Cliente";
            // 
            // cmbClientePrestamo
            // 
            this.cmbClientePrestamo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClientePrestamo.FormattingEnabled = true;
            this.cmbClientePrestamo.Location = new System.Drawing.Point(190, 35);
            this.cmbClientePrestamo.Name = "cmbClientePrestamo";
            this.cmbClientePrestamo.Size = new System.Drawing.Size(220, 23);
            this.cmbClientePrestamo.TabIndex = 1;
            // 
            // lblMonto
            // 
            this.lblMonto.AutoSize = true;
            this.lblMonto.Location = new System.Drawing.Point(20, 78);
            this.lblMonto.Name = "lblMonto";
            this.lblMonto.Size = new System.Drawing.Size(113, 15);
            this.lblMonto.TabIndex = 2;
            this.lblMonto.Text = "Monto del préstamo";
            // 
            // nudMonto
            // 
            this.nudMonto.DecimalPlaces = 2;
            this.nudMonto.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            this.nudMonto.Location = new System.Drawing.Point(190, 75);
            this.nudMonto.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.nudMonto.Name = "nudMonto";
            this.nudMonto.Size = new System.Drawing.Size(220, 23);
            this.nudMonto.TabIndex = 3;
            this.nudMonto.ThousandsSeparator = true;
            // 
            // lblTasa
            // 
            this.lblTasa.AutoSize = true;
            this.lblTasa.Location = new System.Drawing.Point(20, 118);
            this.lblTasa.Name = "lblTasa";
            this.lblTasa.Size = new System.Drawing.Size(138, 15);
            this.lblTasa.TabIndex = 4;
            this.lblTasa.Text = "Tasa de interés anual (%)";
            // 
            // nudTasa
            // 
            this.nudTasa.DecimalPlaces = 2;
            this.nudTasa.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.nudTasa.Location = new System.Drawing.Point(190, 115);
            this.nudTasa.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.nudTasa.Name = "nudTasa";
            this.nudTasa.Size = new System.Drawing.Size(220, 23);
            this.nudTasa.TabIndex = 5;
            // 
            // lblCuotas
            // 
            this.lblCuotas.AutoSize = true;
            this.lblCuotas.Location = new System.Drawing.Point(20, 158);
            this.lblCuotas.Name = "lblCuotas";
            this.lblCuotas.Size = new System.Drawing.Size(105, 15);
            this.lblCuotas.TabIndex = 6;
            this.lblCuotas.Text = "Número de cuotas";
            // 
            // nudCuotas
            // 
            this.nudCuotas.Location = new System.Drawing.Point(190, 155);
            this.nudCuotas.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.nudCuotas.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCuotas.Name = "nudCuotas";
            this.nudCuotas.Size = new System.Drawing.Size(220, 23);
            this.nudCuotas.TabIndex = 7;
            this.nudCuotas.Value = new decimal(new int[] { 12, 0, 0, 0 });
            // 
            // lblPeriodicidad
            // 
            this.lblPeriodicidad.AutoSize = true;
            this.lblPeriodicidad.Location = new System.Drawing.Point(20, 198);
            this.lblPeriodicidad.Name = "lblPeriodicidad";
            this.lblPeriodicidad.Size = new System.Drawing.Size(70, 15);
            this.lblPeriodicidad.TabIndex = 8;
            this.lblPeriodicidad.Text = "Periodicidad";
            // 
            // cmbPeriodicidad
            // 
            this.cmbPeriodicidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPeriodicidad.FormattingEnabled = true;
            this.cmbPeriodicidad.Items.AddRange(new object[] {
            "Semanal",
            "Quincenal",
            "Mensual"});
            this.cmbPeriodicidad.Location = new System.Drawing.Point(190, 195);
            this.cmbPeriodicidad.Name = "cmbPeriodicidad";
            this.cmbPeriodicidad.Size = new System.Drawing.Size(220, 23);
            this.cmbPeriodicidad.TabIndex = 9;
            // 
            // lblFechaInicio
            // 
            this.lblFechaInicio.AutoSize = true;
            this.lblFechaInicio.Location = new System.Drawing.Point(20, 238);
            this.lblFechaInicio.Name = "lblFechaInicio";
            this.lblFechaInicio.Size = new System.Drawing.Size(86, 15);
            this.lblFechaInicio.TabIndex = 10;
            this.lblFechaInicio.Text = "Fecha de inicio";
            // 
            // dtpFechaInicio
            // 
            this.dtpFechaInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaInicio.Location = new System.Drawing.Point(190, 235);
            this.dtpFechaInicio.Name = "dtpFechaInicio";
            this.dtpFechaInicio.Size = new System.Drawing.Size(220, 23);
            this.dtpFechaInicio.TabIndex = 11;
            // 
            // btnOtorgar
            // 
            this.btnOtorgar.BackColor = System.Drawing.Color.SteelBlue;
            this.btnOtorgar.FlatAppearance.BorderSize = 0;
            this.btnOtorgar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOtorgar.ForeColor = System.Drawing.Color.White;
            this.btnOtorgar.Location = new System.Drawing.Point(20, 285);
            this.btnOtorgar.Name = "btnOtorgar";
            this.btnOtorgar.Size = new System.Drawing.Size(390, 38);
            this.btnOtorgar.TabIndex = 12;
            this.btnOtorgar.Text = "Otorgar préstamo";
            this.btnOtorgar.UseVisualStyleBackColor = false;
            this.btnOtorgar.Click += new System.EventHandler(this.btnOtorgar_Click);
            // 
            // grpReglas
            // 
            this.grpReglas.Controls.Add(this.lblReglas);
            this.grpReglas.Location = new System.Drawing.Point(480, 20);
            this.grpReglas.Name = "grpReglas";
            this.grpReglas.Size = new System.Drawing.Size(440, 200);
            this.grpReglas.TabIndex = 1;
            this.grpReglas.TabStop = false;
            this.grpReglas.Text = "Reglas para otorgar un préstamo";
            // 
            // lblReglas
            // 
            this.lblReglas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReglas.ForeColor = System.Drawing.Color.DimGray;
            this.lblReglas.Location = new System.Drawing.Point(3, 19);
            this.lblReglas.Name = "lblReglas";
            this.lblReglas.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.lblReglas.Size = new System.Drawing.Size(434, 178);
            this.lblReglas.TabIndex = 0;
            this.lblReglas.Text = "• El cliente debe existir y estar activo.\r\n\r\n• El cliente no puede tener un préstamo en mora.\r\n\r\n• La cuota mensual equivalente no puede superar el 40% del ingreso mensual del cliente.\r\n\r\n• El monto debe ser mayor que cero, la tasa debe estar entre 0 y 100, y las cuotas entre 1 y 120.";
            // 
            // tabPrestamos
            // 
            this.tabPrestamos.Controls.Add(this.dgvPrestamos);
            this.tabPrestamos.Controls.Add(this.pnlDetalle);
            this.tabPrestamos.Controls.Add(this.pnlFiltro);
            this.tabPrestamos.Location = new System.Drawing.Point(4, 24);
            this.tabPrestamos.Name = "tabPrestamos";
            this.tabPrestamos.Padding = new System.Windows.Forms.Padding(8);
            this.tabPrestamos.Size = new System.Drawing.Size(992, 567);
            this.tabPrestamos.TabIndex = 2;
            this.tabPrestamos.Text = "Préstamos";
            this.tabPrestamos.UseVisualStyleBackColor = true;
            // 
            // dgvPrestamos
            // 
            this.dgvPrestamos.AllowUserToAddRows = false;
            this.dgvPrestamos.AllowUserToDeleteRows = false;
            this.dgvPrestamos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPrestamos.BackgroundColor = System.Drawing.Color.White;
            this.dgvPrestamos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPrestamos.Location = new System.Drawing.Point(8, 58);
            this.dgvPrestamos.MultiSelect = false;
            this.dgvPrestamos.Name = "dgvPrestamos";
            this.dgvPrestamos.ReadOnly = true;
            this.dgvPrestamos.RowHeadersVisible = false;
            this.dgvPrestamos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrestamos.Size = new System.Drawing.Size(976, 241);
            this.dgvPrestamos.TabIndex = 1;
            this.dgvPrestamos.SelectionChanged += new System.EventHandler(this.dgvPrestamos_SelectionChanged);
            // 
            // pnlDetalle
            // 
            this.pnlDetalle.Controls.Add(this.grpCuotas);
            this.pnlDetalle.Controls.Add(this.grpPagos);
            this.pnlDetalle.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDetalle.Location = new System.Drawing.Point(8, 299);
            this.pnlDetalle.Name = "pnlDetalle";
            this.pnlDetalle.Size = new System.Drawing.Size(976, 260);
            this.pnlDetalle.TabIndex = 2;
            // 
            // grpCuotas
            // 
            this.grpCuotas.Controls.Add(this.dgvCuotas);
            this.grpCuotas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpCuotas.Location = new System.Drawing.Point(0, 0);
            this.grpCuotas.Name = "grpCuotas";
            this.grpCuotas.Size = new System.Drawing.Size(676, 260);
            this.grpCuotas.TabIndex = 0;
            this.grpCuotas.TabStop = false;
            this.grpCuotas.Text = "Cuotas del préstamo seleccionado";
            // 
            // dgvCuotas
            // 
            this.dgvCuotas.AllowUserToAddRows = false;
            this.dgvCuotas.AllowUserToDeleteRows = false;
            this.dgvCuotas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCuotas.BackgroundColor = System.Drawing.Color.White;
            this.dgvCuotas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCuotas.Location = new System.Drawing.Point(3, 19);
            this.dgvCuotas.MultiSelect = false;
            this.dgvCuotas.Name = "dgvCuotas";
            this.dgvCuotas.ReadOnly = true;
            this.dgvCuotas.RowHeadersVisible = false;
            this.dgvCuotas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCuotas.Size = new System.Drawing.Size(670, 238);
            this.dgvCuotas.TabIndex = 0;
            // 
            // grpPagos
            // 
            this.grpPagos.Controls.Add(this.dgvPagos);
            this.grpPagos.Dock = System.Windows.Forms.DockStyle.Right;
            this.grpPagos.Location = new System.Drawing.Point(676, 0);
            this.grpPagos.Name = "grpPagos";
            this.grpPagos.Size = new System.Drawing.Size(300, 260);
            this.grpPagos.TabIndex = 1;
            this.grpPagos.TabStop = false;
            this.grpPagos.Text = "Pagos registrados";
            // 
            // dgvPagos
            // 
            this.dgvPagos.AllowUserToAddRows = false;
            this.dgvPagos.AllowUserToDeleteRows = false;
            this.dgvPagos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPagos.BackgroundColor = System.Drawing.Color.White;
            this.dgvPagos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPagos.Location = new System.Drawing.Point(3, 19);
            this.dgvPagos.MultiSelect = false;
            this.dgvPagos.Name = "dgvPagos";
            this.dgvPagos.ReadOnly = true;
            this.dgvPagos.RowHeadersVisible = false;
            this.dgvPagos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPagos.Size = new System.Drawing.Size(294, 238);
            this.dgvPagos.TabIndex = 0;
            // 
            // pnlFiltro
            // 
            this.pnlFiltro.Controls.Add(this.lblFiltro);
            this.pnlFiltro.Controls.Add(this.cmbFiltroEstado);
            this.pnlFiltro.Controls.Add(this.btnCancelarPrestamo);
            this.pnlFiltro.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltro.Location = new System.Drawing.Point(8, 8);
            this.pnlFiltro.Name = "pnlFiltro";
            this.pnlFiltro.Size = new System.Drawing.Size(976, 50);
            this.pnlFiltro.TabIndex = 0;
            // 
            // lblFiltro
            // 
            this.lblFiltro.AutoSize = true;
            this.lblFiltro.Location = new System.Drawing.Point(10, 17);
            this.lblFiltro.Name = "lblFiltro";
            this.lblFiltro.Size = new System.Drawing.Size(107, 15);
            this.lblFiltro.TabIndex = 0;
            this.lblFiltro.Text = "Filtrar por estado:";
            // 
            // cmbFiltroEstado
            // 
            this.cmbFiltroEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroEstado.FormattingEnabled = true;
            this.cmbFiltroEstado.Items.AddRange(new object[] {
            "Todos",
            "Activo",
            "En mora",
            "Pagado",
            "Cancelado"});
            this.cmbFiltroEstado.Location = new System.Drawing.Point(140, 13);
            this.cmbFiltroEstado.Name = "cmbFiltroEstado";
            this.cmbFiltroEstado.Size = new System.Drawing.Size(150, 23);
            this.cmbFiltroEstado.TabIndex = 1;
            this.cmbFiltroEstado.SelectedIndexChanged += new System.EventHandler(this.cmbFiltroEstado_SelectedIndexChanged);
            // 
            // btnCancelarPrestamo
            // 
            this.btnCancelarPrestamo.BackColor = System.Drawing.Color.Firebrick;
            this.btnCancelarPrestamo.FlatAppearance.BorderSize = 0;
            this.btnCancelarPrestamo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelarPrestamo.ForeColor = System.Drawing.Color.White;
            this.btnCancelarPrestamo.Location = new System.Drawing.Point(320, 10);
            this.btnCancelarPrestamo.Name = "btnCancelarPrestamo";
            this.btnCancelarPrestamo.Size = new System.Drawing.Size(220, 30);
            this.btnCancelarPrestamo.TabIndex = 2;
            this.btnCancelarPrestamo.Text = "Cancelar préstamo seleccionado";
            this.btnCancelarPrestamo.UseVisualStyleBackColor = false;
            this.btnCancelarPrestamo.Click += new System.EventHandler(this.btnCancelarPrestamo_Click);
            // 
            // tabPagos
            // 
            this.tabPagos.Controls.Add(this.dgvPrestamosPago);
            this.tabPagos.Controls.Add(this.pnlPago);
            this.tabPagos.Controls.Add(this.lblPagoAyuda);
            this.tabPagos.Location = new System.Drawing.Point(4, 24);
            this.tabPagos.Name = "tabPagos";
            this.tabPagos.Padding = new System.Windows.Forms.Padding(8);
            this.tabPagos.Size = new System.Drawing.Size(992, 567);
            this.tabPagos.TabIndex = 3;
            this.tabPagos.Text = "Registrar pago";
            this.tabPagos.UseVisualStyleBackColor = true;
            // 
            // dgvPrestamosPago
            // 
            this.dgvPrestamosPago.AllowUserToAddRows = false;
            this.dgvPrestamosPago.AllowUserToDeleteRows = false;
            this.dgvPrestamosPago.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPrestamosPago.BackgroundColor = System.Drawing.Color.White;
            this.dgvPrestamosPago.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPrestamosPago.Location = new System.Drawing.Point(8, 38);
            this.dgvPrestamosPago.MultiSelect = false;
            this.dgvPrestamosPago.Name = "dgvPrestamosPago";
            this.dgvPrestamosPago.ReadOnly = true;
            this.dgvPrestamosPago.RowHeadersVisible = false;
            this.dgvPrestamosPago.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrestamosPago.Size = new System.Drawing.Size(976, 401);
            this.dgvPrestamosPago.TabIndex = 1;
            // 
            // pnlPago
            // 
            this.pnlPago.Controls.Add(this.lblMontoPago);
            this.pnlPago.Controls.Add(this.nudMontoPago);
            this.pnlPago.Controls.Add(this.lblFechaPago);
            this.pnlPago.Controls.Add(this.dtpFechaPago);
            this.pnlPago.Controls.Add(this.btnRegistrarPago);
            this.pnlPago.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPago.Location = new System.Drawing.Point(8, 439);
            this.pnlPago.Name = "pnlPago";
            this.pnlPago.Size = new System.Drawing.Size(976, 120);
            this.pnlPago.TabIndex = 2;
            // 
            // lblMontoPago
            // 
            this.lblMontoPago.AutoSize = true;
            this.lblMontoPago.Location = new System.Drawing.Point(20, 25);
            this.lblMontoPago.Name = "lblMontoPago";
            this.lblMontoPago.Size = new System.Drawing.Size(85, 15);
            this.lblMontoPago.TabIndex = 0;
            this.lblMontoPago.Text = "Monto a pagar";
            // 
            // nudMontoPago
            // 
            this.nudMontoPago.DecimalPlaces = 2;
            this.nudMontoPago.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            this.nudMontoPago.Location = new System.Drawing.Point(140, 22);
            this.nudMontoPago.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.nudMontoPago.Name = "nudMontoPago";
            this.nudMontoPago.Size = new System.Drawing.Size(180, 23);
            this.nudMontoPago.TabIndex = 1;
            this.nudMontoPago.ThousandsSeparator = true;
            // 
            // lblFechaPago
            // 
            this.lblFechaPago.AutoSize = true;
            this.lblFechaPago.Location = new System.Drawing.Point(20, 65);
            this.lblFechaPago.Name = "lblFechaPago";
            this.lblFechaPago.Size = new System.Drawing.Size(83, 15);
            this.lblFechaPago.TabIndex = 2;
            this.lblFechaPago.Text = "Fecha del pago";
            // 
            // dtpFechaPago
            // 
            this.dtpFechaPago.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaPago.Location = new System.Drawing.Point(140, 62);
            this.dtpFechaPago.Name = "dtpFechaPago";
            this.dtpFechaPago.Size = new System.Drawing.Size(180, 23);
            this.dtpFechaPago.TabIndex = 3;
            // 
            // btnRegistrarPago
            // 
            this.btnRegistrarPago.BackColor = System.Drawing.Color.SteelBlue;
            this.btnRegistrarPago.FlatAppearance.BorderSize = 0;
            this.btnRegistrarPago.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrarPago.ForeColor = System.Drawing.Color.White;
            this.btnRegistrarPago.Location = new System.Drawing.Point(360, 22);
            this.btnRegistrarPago.Name = "btnRegistrarPago";
            this.btnRegistrarPago.Size = new System.Drawing.Size(200, 63);
            this.btnRegistrarPago.TabIndex = 4;
            this.btnRegistrarPago.Text = "Registrar pago";
            this.btnRegistrarPago.UseVisualStyleBackColor = false;
            this.btnRegistrarPago.Click += new System.EventHandler(this.btnRegistrarPago_Click);
            // 
            // lblPagoAyuda
            // 
            this.lblPagoAyuda.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPagoAyuda.Location = new System.Drawing.Point(8, 8);
            this.lblPagoAyuda.Name = "lblPagoAyuda";
            this.lblPagoAyuda.Size = new System.Drawing.Size(976, 30);
            this.lblPagoAyuda.TabIndex = 0;
            this.lblPagoAyuda.Text = "Seleccione en la tabla el préstamo al que desea abonar:";
            this.lblPagoAyuda.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabReporte
            // 
            this.tabReporte.Controls.Add(this.pnlTotales);
            this.tabReporte.Controls.Add(this.dgvResumen);
            this.tabReporte.Location = new System.Drawing.Point(4, 24);
            this.tabReporte.Name = "tabReporte";
            this.tabReporte.Padding = new System.Windows.Forms.Padding(8);
            this.tabReporte.Size = new System.Drawing.Size(992, 567);
            this.tabReporte.TabIndex = 4;
            this.tabReporte.Text = "Reporte de cartera";
            this.tabReporte.UseVisualStyleBackColor = true;
            // 
            // pnlTotales
            // 
            this.pnlTotales.Controls.Add(this.lblTotalPorCobrar);
            this.pnlTotales.Controls.Add(this.lblTotalCobrado);
            this.pnlTotales.Controls.Add(this.btnActualizarReporte);
            this.pnlTotales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotales.Location = new System.Drawing.Point(8, 178);
            this.pnlTotales.Name = "pnlTotales";
            this.pnlTotales.Size = new System.Drawing.Size(976, 381);
            this.pnlTotales.TabIndex = 1;
            // 
            // lblTotalPorCobrar
            // 
            this.lblTotalPorCobrar.AutoSize = true;
            this.lblTotalPorCobrar.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPorCobrar.Location = new System.Drawing.Point(20, 25);
            this.lblTotalPorCobrar.Name = "lblTotalPorCobrar";
            this.lblTotalPorCobrar.Size = new System.Drawing.Size(178, 25);
            this.lblTotalPorCobrar.TabIndex = 0;
            this.lblTotalPorCobrar.Text = "Total por cobrar: 0.00";
            // 
            // lblTotalCobrado
            // 
            this.lblTotalCobrado.AutoSize = true;
            this.lblTotalCobrado.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCobrado.Location = new System.Drawing.Point(20, 65);
            this.lblTotalCobrado.Name = "lblTotalCobrado";
            this.lblTotalCobrado.Size = new System.Drawing.Size(160, 25);
            this.lblTotalCobrado.TabIndex = 1;
            this.lblTotalCobrado.Text = "Total cobrado: 0.00";
            // 
            // btnActualizarReporte
            // 
            this.btnActualizarReporte.BackColor = System.Drawing.Color.SteelBlue;
            this.btnActualizarReporte.FlatAppearance.BorderSize = 0;
            this.btnActualizarReporte.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizarReporte.ForeColor = System.Drawing.Color.White;
            this.btnActualizarReporte.Location = new System.Drawing.Point(20, 115);
            this.btnActualizarReporte.Name = "btnActualizarReporte";
            this.btnActualizarReporte.Size = new System.Drawing.Size(160, 32);
            this.btnActualizarReporte.TabIndex = 2;
            this.btnActualizarReporte.Text = "Actualizar reporte";
            this.btnActualizarReporte.UseVisualStyleBackColor = false;
            this.btnActualizarReporte.Click += new System.EventHandler(this.btnActualizarReporte_Click);
            // 
            // dgvResumen
            // 
            this.dgvResumen.AllowUserToAddRows = false;
            this.dgvResumen.AllowUserToDeleteRows = false;
            this.dgvResumen.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResumen.BackgroundColor = System.Drawing.Color.White;
            this.dgvResumen.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvResumen.Location = new System.Drawing.Point(8, 8);
            this.dgvResumen.MultiSelect = false;
            this.dgvResumen.Name = "dgvResumen";
            this.dgvResumen.ReadOnly = true;
            this.dgvResumen.RowHeadersVisible = false;
            this.dgvResumen.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResumen.Size = new System.Drawing.Size(976, 170);
            this.dgvResumen.TabIndex = 0;
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.tabPrincipal);
            this.Controls.Add(this.pnlTitulo);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PrestaFácil - Préstamos Personales";
            this.Load += new System.EventHandler(this.FormPrincipal_Load);
            this.pnlTitulo.ResumeLayout(false);
            this.tabPrincipal.ResumeLayout(false);
            this.tabClientes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).EndInit();
            this.grpCliente.ResumeLayout(false);
            this.grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudIngreso)).EndInit();
            this.pnlBusqueda.ResumeLayout(false);
            this.pnlBusqueda.PerformLayout();
            this.tabOtorgar.ResumeLayout(false);
            this.grpOtorgar.ResumeLayout(false);
            this.grpOtorgar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMonto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTasa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCuotas)).EndInit();
            this.grpReglas.ResumeLayout(false);
            this.tabPrestamos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamos)).EndInit();
            this.pnlDetalle.ResumeLayout(false);
            this.grpCuotas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCuotas)).EndInit();
            this.grpPagos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPagos)).EndInit();
            this.pnlFiltro.ResumeLayout(false);
            this.pnlFiltro.PerformLayout();
            this.tabPagos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamosPago)).EndInit();
            this.pnlPago.ResumeLayout(false);
            this.pnlPago.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMontoPago)).EndInit();
            this.tabReporte.ResumeLayout(false);
            this.pnlTotales.ResumeLayout(false);
            this.pnlTotales.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResumen)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TabControl tabPrincipal;
        private System.Windows.Forms.TabPage tabClientes;
        private System.Windows.Forms.DataGridView dgvClientes;
        private System.Windows.Forms.GroupBox grpCliente;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblCedula;
        private System.Windows.Forms.TextBox txtCedula;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblIngreso;
        private System.Windows.Forms.NumericUpDown nudIngreso;
        private System.Windows.Forms.Button btnRegistrarCliente;
        private System.Windows.Forms.Button btnModificarCliente;
        private System.Windows.Forms.Button btnDesactivarCliente;
        private System.Windows.Forms.Button btnReactivarCliente;
        private System.Windows.Forms.Button btnLimpiarCliente;
        private System.Windows.Forms.Label lblAyudaCliente;
        private System.Windows.Forms.Panel pnlBusqueda;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnMostrarTodos;
        private System.Windows.Forms.TabPage tabOtorgar;
        private System.Windows.Forms.GroupBox grpOtorgar;
        private System.Windows.Forms.Label lblClientePrestamo;
        private System.Windows.Forms.ComboBox cmbClientePrestamo;
        private System.Windows.Forms.Label lblMonto;
        private System.Windows.Forms.NumericUpDown nudMonto;
        private System.Windows.Forms.Label lblTasa;
        private System.Windows.Forms.NumericUpDown nudTasa;
        private System.Windows.Forms.Label lblCuotas;
        private System.Windows.Forms.NumericUpDown nudCuotas;
        private System.Windows.Forms.Label lblPeriodicidad;
        private System.Windows.Forms.ComboBox cmbPeriodicidad;
        private System.Windows.Forms.Label lblFechaInicio;
        private System.Windows.Forms.DateTimePicker dtpFechaInicio;
        private System.Windows.Forms.Button btnOtorgar;
        private System.Windows.Forms.GroupBox grpReglas;
        private System.Windows.Forms.Label lblReglas;
        private System.Windows.Forms.TabPage tabPrestamos;
        private System.Windows.Forms.DataGridView dgvPrestamos;
        private System.Windows.Forms.Panel pnlDetalle;
        private System.Windows.Forms.GroupBox grpCuotas;
        private System.Windows.Forms.DataGridView dgvCuotas;
        private System.Windows.Forms.GroupBox grpPagos;
        private System.Windows.Forms.DataGridView dgvPagos;
        private System.Windows.Forms.Panel pnlFiltro;
        private System.Windows.Forms.Label lblFiltro;
        private System.Windows.Forms.ComboBox cmbFiltroEstado;
        private System.Windows.Forms.Button btnCancelarPrestamo;
        private System.Windows.Forms.TabPage tabPagos;
        private System.Windows.Forms.DataGridView dgvPrestamosPago;
        private System.Windows.Forms.Panel pnlPago;
        private System.Windows.Forms.Label lblMontoPago;
        private System.Windows.Forms.NumericUpDown nudMontoPago;
        private System.Windows.Forms.Label lblFechaPago;
        private System.Windows.Forms.DateTimePicker dtpFechaPago;
        private System.Windows.Forms.Button btnRegistrarPago;
        private System.Windows.Forms.Label lblPagoAyuda;
        private System.Windows.Forms.TabPage tabReporte;
        private System.Windows.Forms.Panel pnlTotales;
        private System.Windows.Forms.Label lblTotalPorCobrar;
        private System.Windows.Forms.Label lblTotalCobrado;
        private System.Windows.Forms.Button btnActualizarReporte;
        private System.Windows.Forms.DataGridView dgvResumen;
    }
}
