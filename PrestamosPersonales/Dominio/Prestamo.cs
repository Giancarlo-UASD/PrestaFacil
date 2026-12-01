namespace PrestamosPersonales.Dominio;

public class Prestamo
{
    private readonly List<Cuota> cuotas = new List<Cuota>();
    private readonly List<Pago> pagos = new List<Pago>();

    public int Id { get; set; }
    public Cliente Cliente { get; private set; }
    public decimal Monto { get; private set; }
    public decimal TasaAnual { get; private set; }
    public int NumeroCuotas { get; private set; }
    public Periodicidad Periodicidad { get; private set; }
    public DateTime FechaInicio { get; private set; }
    public EstadoPrestamo Estado { get; private set; }

    public IReadOnlyList<Cuota> Cuotas => cuotas;
    public IReadOnlyList<Pago> Pagos => pagos;

    public decimal TasaPorPeriodo => TasaAnual / 100m / Periodicidad.PeriodosPorAnio;
    public decimal SaldoPendiente => cuotas.Sum(c => c.Saldo);

    public Prestamo(int id, Cliente cliente, decimal monto, decimal tasaAnual, int numeroCuotas,
                    Periodicidad periodicidad, DateTime fechaInicio, EstadoPrestamo estado)
    {
        if (cliente == null)
            throw new ArgumentException("El préstamo necesita un cliente.");

        if (monto <= 0)
            throw new ArgumentException("El monto debe ser mayor que cero.");

        if (tasaAnual < 0 || tasaAnual > 100)
            throw new ArgumentException("La tasa anual debe estar entre 0 y 100.");

        if (numeroCuotas < 1 || numeroCuotas > 120)
            throw new ArgumentException("El número de cuotas debe estar entre 1 y 120.");

        Id = id;
        Cliente = cliente;
        Monto = monto;
        TasaAnual = tasaAnual;
        NumeroCuotas = numeroCuotas;
        Periodicidad = periodicidad;
        FechaInicio = fechaInicio;
        Estado = estado;
    }

    // Regla de negocio 1 (cálculo): cuota fija con la fórmula del sistema francés.
    public decimal CalcularCuotaFija()
    {
        if (TasaPorPeriodo == 0)
            return Math.Round(Monto / NumeroCuotas, 2);

        double tasa = (double)TasaPorPeriodo;
        double factor = tasa / (1 - Math.Pow(1 + tasa, -NumeroCuotas));
        return Math.Round(Monto * (decimal)factor, 2);
    }

    // Convierte la cuota a su equivalente mensual para compararla con el ingreso del cliente.
    public decimal CalcularCuotaMensualEquivalente()
    {
        return Math.Round(CalcularCuotaFija() * Periodicidad.PeriodosPorAnio / 12m, 2);
    }

    public void GenerarCuotas()
    {
        cuotas.Clear();

        decimal cuotaFija = CalcularCuotaFija();
        decimal saldo = Monto;
        DateTime fecha = FechaInicio;

        for (int numero = 1; numero <= NumeroCuotas; numero++)
        {
            fecha = Periodicidad.SiguienteFecha(fecha);

            decimal interes = Math.Round(saldo * TasaPorPeriodo, 2);
            decimal capital = cuotaFija - interes;

            // La última cuota salda el capital restante para absorber el redondeo.
            if (numero == NumeroCuotas)
                capital = saldo;

            saldo -= capital;
            cuotas.Add(new Cuota(0, numero, fecha, capital, interes, 0, 0, EstadoCuota.Pendiente));
        }
    }

    public void AsignarCuotas(List<Cuota> lista)
    {
        cuotas.Clear();
        cuotas.AddRange(lista);
    }

    public void AsignarPagos(List<Pago> lista)
    {
        pagos.Clear();
        pagos.AddRange(lista);
    }

    // Regla basada en estado: el préstamo depende del estado de sus cuotas.
    public void ActualizarEstado(DateTime hoy)
    {
        if (Estado == EstadoPrestamo.Cancelado || cuotas.Count == 0)
            return;

        foreach (Cuota cuota in cuotas)
            cuota.ActualizarEstado(hoy);

        if (SaldoPendiente <= 0)
            Estado = EstadoPrestamo.Pagado;
        else if (cuotas.Any(c => c.Estado == EstadoCuota.Vencida))
            Estado = EstadoPrestamo.EnMora;
        else
            Estado = EstadoPrestamo.Activo;
    }

    // Regla de negocio 2 (proceso con varios objetos): un pago se reparte entre las cuotas,
    // de la más antigua a la más nueva, y actualiza el estado del préstamo.
    // Regla de negocio 3 (restricción): no se aceptan pagos en préstamos cerrados
    // ni pagos que superen el saldo pendiente.
    public Pago Pagar(decimal monto, DateTime fecha)
    {
        if (Estado == EstadoPrestamo.Pagado)
            throw new InvalidOperationException("El préstamo ya está pagado.");

        if (Estado == EstadoPrestamo.Cancelado)
            throw new InvalidOperationException("El préstamo está cancelado.");

        if (fecha.Date < FechaInicio.Date)
            throw new ArgumentException("El pago no puede ser anterior a la fecha de inicio del préstamo.");

        ActualizarEstado(fecha);

        if (monto <= 0)
            throw new ArgumentException("El monto del pago debe ser mayor que cero.");

        if (monto > SaldoPendiente)
            throw new InvalidOperationException("El pago supera el saldo pendiente de " + SaldoPendiente.ToString("N2") + ".");

        decimal restante = monto;

        foreach (Cuota cuota in cuotas.OrderBy(c => c.Numero))
        {
            if (restante <= 0)
                break;

            restante -= cuota.Aplicar(restante, fecha);
        }

        Pago pago = new Pago(0, Id, fecha, monto);
        pagos.Add(pago);

        ActualizarEstado(fecha);
        return pago;
    }

    // Regla de negocio 4 (restricción): solo se cancela un préstamo activo sin pagos.
    public void Cancelar()
    {
        if (Estado != EstadoPrestamo.Activo)
            throw new InvalidOperationException("Solo se puede cancelar un préstamo activo.");

        if (pagos.Count > 0)
            throw new InvalidOperationException("No se puede cancelar un préstamo que ya tiene pagos.");

        Estado = EstadoPrestamo.Cancelado;
    }
}

