namespace PrestamosPersonales.Dominio;

public class Cuota
{
    // Recargo único que se aplica sobre la cuota cuando vence sin estar pagada.
    private const decimal PorcentajeMora = 0.05m;

    public int Id { get; set; }
    public int Numero { get; private set; }
    public DateTime FechaVencimiento { get; private set; }
    public decimal Capital { get; private set; }
    public decimal Interes { get; private set; }
    public decimal Mora { get; private set; }
    public decimal MontoPagado { get; private set; }
    public EstadoCuota Estado { get; private set; }

    public decimal Total => Capital + Interes + Mora;
    public decimal Saldo => Total - MontoPagado;

    public Cuota(int id, int numero, DateTime fechaVencimiento, decimal capital, decimal interes,
                 decimal mora, decimal montoPagado, EstadoCuota estado)
    {
        Id = id;
        Numero = numero;
        FechaVencimiento = fechaVencimiento;
        Capital = capital;
        Interes = interes;
        Mora = mora;
        MontoPagado = montoPagado;
        Estado = estado;
    }

    // Regla basada en estado: una cuota impaga pasa a Vencida y recibe la mora una sola vez.
    public void ActualizarEstado(DateTime hoy)
    {
        if (Saldo <= 0)
        {
            Estado = EstadoCuota.Pagada;
            return;
        }

        if (hoy.Date > FechaVencimiento.Date)
        {
            if (Mora == 0)
                Mora = Math.Round((Capital + Interes) * PorcentajeMora, 2);

            Estado = EstadoCuota.Vencida;
        }
        else
        {
            Estado = EstadoCuota.Pendiente;
        }
    }

    // Devuelve cuánto del monto recibido se usó en esta cuota.
    public decimal Aplicar(decimal monto, DateTime hoy)
    {
        decimal usado = Math.Min(monto, Saldo);
        MontoPagado += usado;
        ActualizarEstado(hoy);
        return usado;
    }
}

