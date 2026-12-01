using PrestamosPersonales.Datos;
using PrestamosPersonales.Dominio;
using PrestamosPersonales.Servicios;

namespace PrestamosPersonales;

public partial class FormPrincipal : Form
{
    private readonly ClienteRepositorio clienteRepo;
    private readonly PrestamoRepositorio prestamoRepo;
    private readonly PrestamoServicio servicio;

    public FormPrincipal(ClienteRepositorio clienteRepo, PrestamoRepositorio prestamoRepo, PrestamoServicio servicio)
    {
        InitializeComponent();

        this.clienteRepo = clienteRepo;
        this.prestamoRepo = prestamoRepo;
        this.servicio = servicio;
    }

    // ------------------------------------------------------------------
    // Eventos generales
    // ------------------------------------------------------------------

    private void FormPrincipal_Load(object sender, EventArgs e)
    {
        cmbPeriodicidad.SelectedIndex = 2;   // Mensual
        cmbFiltroEstado.SelectedIndex = 0;   // Todos

        Ejecutar(RefrescarPestanaActual);
    }

    // Cada vez que se cambia de pestaña se vuelven a cargar sus datos.
    private void tabPrincipal_SelectedIndexChanged(object sender, EventArgs e)
    {
        Ejecutar(RefrescarPestanaActual);
    }

    private void RefrescarPestanaActual()
    {
        if (tabPrincipal.SelectedTab == tabClientes) RefrescarClientes();
        else if (tabPrincipal.SelectedTab == tabOtorgar) CargarClientesActivos();
        else if (tabPrincipal.SelectedTab == tabPrestamos) RefrescarPrestamos();
        else if (tabPrincipal.SelectedTab == tabPagos) RefrescarPagos();
        else if (tabPrincipal.SelectedTab == tabReporte) RefrescarReporte();
    }

    // ------------------------------------------------------------------
    // Pestaña: Clientes
    // ------------------------------------------------------------------

    private void btnBuscar_Click(object sender, EventArgs e)
    {
        Ejecutar(RefrescarClientes);
    }

    private void btnMostrarTodos_Click(object sender, EventArgs e)
    {
        txtBuscar.Clear();
        Ejecutar(RefrescarClientes);
    }

    private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        // Al seleccionar un cliente en la tabla, sus datos pasan a los campos.
        int id = (int)dgvClientes.Rows[e.RowIndex].Cells["Id"].Value;
        Cliente cliente = clienteRepo.ObtenerPorId(id);

        if (cliente == null)
            return;

        txtNombre.Text = cliente.Nombre;
        txtCedula.Text = cliente.Cedula;
        txtTelefono.Text = cliente.Telefono;
        nudIngreso.Value = Math.Min(cliente.IngresoMensual, nudIngreso.Maximum);
    }

    private void btnRegistrarCliente_Click(object sender, EventArgs e)
    {
        Ejecutar(RegistrarCliente);
    }

    private void btnModificarCliente_Click(object sender, EventArgs e)
    {
        Ejecutar(ModificarCliente);
    }

    private void btnDesactivarCliente_Click(object sender, EventArgs e)
    {
        Ejecutar(DesactivarCliente);
    }

    private void btnReactivarCliente_Click(object sender, EventArgs e)
    {
        Ejecutar(ReactivarCliente);
    }

    private void btnLimpiarCliente_Click(object sender, EventArgs e)
    {
        LimpiarCamposCliente();
    }

    private void RegistrarCliente()
    {
        Cliente cliente = new Cliente(0, txtNombre.Text.Trim(), txtCedula.Text.Trim(),
            txtTelefono.Text.Trim(), nudIngreso.Value, true);
        clienteRepo.Insertar(cliente);

        MessageBox.Show("Cliente registrado con Id " + cliente.Id + ".", "Cliente registrado",
            MessageBoxButtons.OK, MessageBoxIcon.Information);

        LimpiarCamposCliente();
        RefrescarClientes();
    }

    private void ModificarCliente()
    {
        int id = IdSeleccionado(dgvClientes, "Seleccione en la tabla el cliente que desea modificar.");
        if (id == 0)
            return;

        Cliente cliente = clienteRepo.ObtenerPorId(id);

        if (cliente == null)
        {
            MessageBox.Show("El cliente no existe.", "Modificar cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        cliente.ActualizarDatos(txtNombre.Text.Trim(), txtCedula.Text.Trim(),
            txtTelefono.Text.Trim(), nudIngreso.Value);
        clienteRepo.Actualizar(cliente);

        MessageBox.Show("Cliente actualizado.", "Modificar cliente", MessageBoxButtons.OK, MessageBoxIcon.Information);
        RefrescarClientes();
    }

    private void DesactivarCliente()
    {
        int id = IdSeleccionado(dgvClientes, "Seleccione en la tabla el cliente que desea desactivar.");
        if (id == 0)
            return;

        servicio.DesactivarCliente(id);

        MessageBox.Show("Cliente desactivado.", "Desactivar cliente", MessageBoxButtons.OK, MessageBoxIcon.Information);
        RefrescarClientes();
    }

    private void ReactivarCliente()
    {
        int id = IdSeleccionado(dgvClientes, "Seleccione en la tabla el cliente que desea reactivar.");
        if (id == 0)
            return;

        servicio.ReactivarCliente(id);

        MessageBox.Show("Cliente reactivado.", "Reactivar cliente", MessageBoxButtons.OK, MessageBoxIcon.Information);
        RefrescarClientes();
    }

    // Muestra todos los clientes o, si hay texto en el buscador, solo los que coincidan.
    private void RefrescarClientes()
    {
        string texto = txtBuscar.Text.Trim();
        List<Cliente> lista;

        if (texto == "")
            lista = clienteRepo.Listar();
        else
            lista = clienteRepo.BuscarPorNombre(texto);

        dgvClientes.DataSource = lista.Select(c => new
        {
            c.Id,
            c.Nombre,
            Cédula = c.Cedula,
            Teléfono = c.Telefono,
            Ingreso = c.IngresoMensual.ToString("N2"),
            Estado = c.Activo ? "Activo" : "Inactivo"
        }).ToList();
    }

    private void LimpiarCamposCliente()
    {
        txtNombre.Clear();
        txtCedula.Clear();
        txtTelefono.Clear();
        nudIngreso.Value = 0;
    }

    // ------------------------------------------------------------------
    // Pestaña: Otorgar préstamo
    // ------------------------------------------------------------------

    private void btnOtorgar_Click(object sender, EventArgs e)
    {
        Ejecutar(OtorgarPrestamo);
    }

    private void CargarClientesActivos()
    {
        List<Cliente> activos = clienteRepo.Listar().Where(c => c.Activo).ToList();

        cmbClientePrestamo.DisplayMember = "Nombre";
        cmbClientePrestamo.DataSource = activos;
    }

    private void OtorgarPrestamo()
    {
        Cliente cliente = cmbClientePrestamo.SelectedItem as Cliente;

        if (cliente == null)
        {
            MessageBox.Show("Seleccione un cliente. Si no aparece ninguno, registre uno en la pestaña Clientes.",
                "Otorgar préstamo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Prestamo prestamo = servicio.OtorgarPrestamo(cliente.Id, nudMonto.Value, nudTasa.Value,
            (int)nudCuotas.Value, cmbPeriodicidad.Text, dtpFechaInicio.Value.Date);

        MessageBox.Show("Préstamo otorgado con Id " + prestamo.Id + ".\n" +
                        "Cuota " + prestamo.Periodicidad.Nombre.ToLower() + ": " + prestamo.CalcularCuotaFija().ToString("N2"),
            "Préstamo otorgado", MessageBoxButtons.OK, MessageBoxIcon.Information);

        nudMonto.Value = 0;
    }

    // ------------------------------------------------------------------
    // Pestaña: Préstamos (lista, filtro, detalle y cancelación)
    // ------------------------------------------------------------------

    private void cmbFiltroEstado_SelectedIndexChanged(object sender, EventArgs e)
    {
        Ejecutar(RefrescarPrestamos);
    }

    private void dgvPrestamos_SelectionChanged(object sender, EventArgs e)
    {
        Ejecutar(MostrarDetallePrestamo);
    }

    private void btnCancelarPrestamo_Click(object sender, EventArgs e)
    {
        Ejecutar(CancelarPrestamo);
    }

    private void RefrescarPrestamos()
    {
        servicio.ActualizarEstados();

        List<Prestamo> lista;

        if (cmbFiltroEstado.Text == "Activo") lista = prestamoRepo.ListarPorEstado(EstadoPrestamo.Activo);
        else if (cmbFiltroEstado.Text == "En mora") lista = prestamoRepo.ListarPorEstado(EstadoPrestamo.EnMora);
        else if (cmbFiltroEstado.Text == "Pagado") lista = prestamoRepo.ListarPorEstado(EstadoPrestamo.Pagado);
        else if (cmbFiltroEstado.Text == "Cancelado") lista = prestamoRepo.ListarPorEstado(EstadoPrestamo.Cancelado);
        else lista = prestamoRepo.Listar();

        dgvPrestamos.DataSource = lista.Select(p => new
        {
            p.Id,
            Cliente = p.Cliente.Nombre,
            Monto = p.Monto.ToString("N2"),
            Cuotas = p.NumeroCuotas,
            Periodicidad = p.Periodicidad.Nombre,
            Estado = TextoEstado(p.Estado),
            Saldo = p.SaldoPendiente.ToString("N2")
        }).ToList();

        MostrarDetallePrestamo();
    }

    // Llena las tablas de cuotas y pagos del préstamo seleccionado.
    private void MostrarDetallePrestamo()
    {
        if (dgvPrestamos.CurrentRow == null)
        {
            dgvCuotas.DataSource = null;
            dgvPagos.DataSource = null;
            return;
        }

        int id = (int)dgvPrestamos.CurrentRow.Cells["Id"].Value;
        Prestamo prestamo = prestamoRepo.ObtenerPorId(id);

        if (prestamo == null)
            return;

        dgvCuotas.DataSource = prestamo.Cuotas.Select(c => new
        {
            Cuota = c.Numero,
            Vence = c.FechaVencimiento.ToString("dd/MM/yyyy"),
            Capital = c.Capital.ToString("N2"),
            Interés = c.Interes.ToString("N2"),
            Mora = c.Mora.ToString("N2"),
            Pagado = c.MontoPagado.ToString("N2"),
            Estado = c.Estado.ToString()
        }).ToList();

        dgvPagos.DataSource = prestamo.Pagos.Select(p => new
        {
            Pago = p.Id,
            Fecha = p.Fecha.ToString("dd/MM/yyyy"),
            Monto = p.Monto.ToString("N2")
        }).ToList();
    }

    private void CancelarPrestamo()
    {
        int id = IdSeleccionado(dgvPrestamos, "Seleccione en la tabla el préstamo que desea cancelar.");
        if (id == 0)
            return;

        DialogResult respuesta = MessageBox.Show("¿Desea cancelar el préstamo " + id + "?", "Confirmar",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (respuesta != DialogResult.Yes)
            return;

        servicio.CancelarPrestamo(id);

        MessageBox.Show("Préstamo cancelado.", "Cancelar préstamo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        RefrescarPrestamos();
    }

    // ------------------------------------------------------------------
    // Pestaña: Registrar pago
    // ------------------------------------------------------------------

    private void btnRegistrarPago_Click(object sender, EventArgs e)
    {
        Ejecutar(RegistrarPago);
    }

    // Solo se muestran los préstamos que todavía pueden recibir pagos.
    private void RefrescarPagos()
    {
        servicio.ActualizarEstados();

        List<Prestamo> vigentes = prestamoRepo.Listar()
            .Where(p => p.Estado == EstadoPrestamo.Activo || p.Estado == EstadoPrestamo.EnMora)
            .ToList();

        dgvPrestamosPago.DataSource = vigentes.Select(p => new
        {
            p.Id,
            Cliente = p.Cliente.Nombre,
            Estado = TextoEstado(p.Estado),
            Cuotas = p.NumeroCuotas,
            Saldo = p.SaldoPendiente.ToString("N2")
        }).ToList();
    }

    private void RegistrarPago()
    {
        int id = IdSeleccionado(dgvPrestamosPago, "Seleccione en la tabla el préstamo al que desea pagar.");
        if (id == 0)
            return;

        Pago pago = servicio.RegistrarPago(id, nudMontoPago.Value, dtpFechaPago.Value.Date);
        Prestamo prestamo = prestamoRepo.ObtenerPorId(id);

        MessageBox.Show("Pago " + pago.Id + " registrado.\n" +
                        "Saldo pendiente: " + prestamo.SaldoPendiente.ToString("N2") + "\n" +
                        "Estado del préstamo: " + TextoEstado(prestamo.Estado),
            "Pago registrado", MessageBoxButtons.OK, MessageBoxIcon.Information);

        nudMontoPago.Value = 0;
        RefrescarPagos();
    }

    // ------------------------------------------------------------------
    // Pestaña: Reporte de cartera
    // ------------------------------------------------------------------

    private void btnActualizarReporte_Click(object sender, EventArgs e)
    {
        Ejecutar(RefrescarReporte);
    }

    private void RefrescarReporte()
    {
        servicio.ActualizarEstados();

        dgvResumen.DataSource = prestamoRepo.ResumenPorEstado().Select(fila => new
        {
            Estado = fila.Estado,
            Préstamos = fila.Cantidad,
            MontoOtorgado = fila.MontoTotal.ToString("N2")
        }).ToList();

        if (dgvResumen.Columns["MontoOtorgado"] != null)
            dgvResumen.Columns["MontoOtorgado"].HeaderText = "Monto otorgado";

        lblTotalPorCobrar.Text = "Total por cobrar: " + prestamoRepo.TotalPorCobrar().ToString("N2");
        lblTotalCobrado.Text = "Total cobrado: " + prestamoRepo.TotalCobrado().ToString("N2");
    }

    // ------------------------------------------------------------------
    // Métodos de apoyo
    // ------------------------------------------------------------------

    // Ejecuta una acción y muestra los errores en una ventana, sin cerrar el programa.
    private void Ejecutar(Action accion)
    {
        try
        {
            accion();
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error inesperado", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Devuelve el Id de la fila seleccionada, o 0 si no hay ninguna.
    private int IdSeleccionado(DataGridView tabla, string mensaje)
    {
        if (tabla.CurrentRow == null)
        {
            MessageBox.Show(mensaje, "Seleccione una fila", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return 0;
        }

        return (int)tabla.CurrentRow.Cells["Id"].Value;
    }

    private string TextoEstado(EstadoPrestamo estado)
    {
        if (estado == EstadoPrestamo.EnMora)
            return "En mora";

        return estado.ToString();
    }
}
