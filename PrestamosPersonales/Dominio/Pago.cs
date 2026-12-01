namespace PrestamosPersonales.Dominio;

public class Pago
{
    public int Id { get; set; }
    public int PrestamoId { get; private set; }
    public DateTime Fecha { get; private set; }
    public decimal Monto { get; private set; }

    public Pago(int id, int prestamoId, DateTime fecha, decimal monto)
    {
        if (monto <= 0)
            throw new ArgumentException("El monto del pago debe ser mayor que cero.");

        Id = id;
        PrestamoId = prestamoId;
        Fecha = fecha;
        Monto = monto;
    }
}

