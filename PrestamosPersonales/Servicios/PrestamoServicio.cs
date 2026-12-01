using PrestamosPersonales.Datos;
using PrestamosPersonales.Dominio;

namespace PrestamosPersonales.Servicios;

// Coordina las operaciones que involucran varios objetos y la base de datos.
public class PrestamoServicio
{
    private readonly ClienteRepositorio clientes;
    private readonly PrestamoRepositorio prestamos;

    public PrestamoServicio(ClienteRepositorio clientes, PrestamoRepositorio prestamos)
    {
        this.clientes = clientes;
        this.prestamos = prestamos;
    }

    // Marca cuotas vencidas, aplica mora y actualiza el estado de los préstamos vigentes.
    public void ActualizarEstados()
    {
        foreach (Prestamo prestamo in prestamos.Listar())
        {
            if (prestamo.Estado == EstadoPrestamo.Activo || prestamo.Estado == EstadoPrestamo.EnMora)
            {
                prestamo.ActualizarEstado(DateTime.Today);
                prestamos.Guardar(prestamo);
            }
        }
    }

    // Reglas de otorgamiento: cliente existente y activo, sin mora,
    // y con una cuota mensual que no supere el 40% de su ingreso.
    public Prestamo OtorgarPrestamo(int clienteId, decimal monto, decimal tasaAnual, int numeroCuotas,
                                    string periodicidad, DateTime fechaInicio)
    {
        Cliente cliente = clientes.ObtenerPorId(clienteId);

        if (cliente == null)
            throw new InvalidOperationException("El cliente no existe.");

        if (!cliente.Activo)
            throw new InvalidOperationException("El cliente está inactivo.");

        ActualizarEstados();

        if (prestamos.ClienteTieneMora(clienteId))
            throw new InvalidOperationException("El cliente tiene un préstamo en mora.");

        Prestamo prestamo = new Prestamo(0, cliente, monto, tasaAnual, numeroCuotas,
            Periodicidad.Crear(periodicidad), fechaInicio, EstadoPrestamo.Activo);
        prestamo.GenerarCuotas();

        decimal cuotaMensual = prestamo.CalcularCuotaMensualEquivalente();
        if (!cliente.PuedePagarCuotaMensual(cuotaMensual))
            throw new InvalidOperationException("La cuota mensual equivalente (" + cuotaMensual.ToString("N2") +
                                                ") supera el 40% del ingreso del cliente.");

        prestamos.Insertar(prestamo);
        return prestamo;
    }

    public Pago RegistrarPago(int prestamoId, decimal monto, DateTime fecha)
    {
        Prestamo prestamo = prestamos.ObtenerPorId(prestamoId);

        if (prestamo == null)
            throw new InvalidOperationException("El préstamo no existe.");

        Pago pago = prestamo.Pagar(monto, fecha);
        prestamos.Guardar(prestamo);
        return pago;
    }

    public void CancelarPrestamo(int prestamoId)
    {
        Prestamo prestamo = prestamos.ObtenerPorId(prestamoId);

        if (prestamo == null)
            throw new InvalidOperationException("El préstamo no existe.");

        prestamo.Cancelar();
        prestamos.Guardar(prestamo);
    }

    // Desactivación lógica: el cliente no se borra, solo se marca como inactivo.
    public void DesactivarCliente(int clienteId)
    {
        Cliente cliente = clientes.ObtenerPorId(clienteId);

        if (cliente == null)
            throw new InvalidOperationException("El cliente no existe.");

        ActualizarEstados();

        if (prestamos.ClienteTienePrestamosVigentes(clienteId))
            throw new InvalidOperationException("No se puede desactivar un cliente con préstamos vigentes.");

        cliente.Desactivar();
        clientes.Actualizar(cliente);
    }

    public void ReactivarCliente(int clienteId)
    {
        Cliente cliente = clientes.ObtenerPorId(clienteId);

        if (cliente == null)
            throw new InvalidOperationException("El cliente no existe.");

        cliente.Activar();
        clientes.Actualizar(cliente);
    }
}

