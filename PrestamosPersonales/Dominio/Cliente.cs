namespace PrestamosPersonales.Dominio;

public class Cliente
{
    // La cuota mensual de un préstamo no puede superar este porcentaje del ingreso.
    private const decimal PorcentajeMaximoIngreso = 0.40m;

    public int Id { get; set; }
    public string Nombre { get; private set; }
    public string Cedula { get; private set; }
    public string Telefono { get; private set; }
    public decimal IngresoMensual { get; private set; }
    public bool Activo { get; private set; }

    public Cliente(int id, string nombre, string cedula, string telefono, decimal ingresoMensual, bool activo)
    {
        Id = id;
        ActualizarDatos(nombre, cedula, telefono, ingresoMensual);
        Activo = activo;
    }

    public void ActualizarDatos(string nombre, string cedula, string telefono, decimal ingresoMensual)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre es obligatorio.");

        if (cedula == null || cedula.Length != 11 || !cedula.All(char.IsDigit))
            throw new ArgumentException("La cédula debe tener 11 dígitos numéricos.");

        if (ingresoMensual <= 0)
            throw new ArgumentException("El ingreso mensual debe ser mayor que cero.");

        Nombre = nombre.Trim();
        Cedula = cedula;
        Telefono = telefono == null ? "" : telefono.Trim();
        IngresoMensual = ingresoMensual;
    }

    public void Desactivar()
    {
        Activo = false;
    }

    public void Activar()
    {
        Activo = true;
    }

    public bool PuedePagarCuotaMensual(decimal cuotaMensual)
    {
        return cuotaMensual <= IngresoMensual * PorcentajeMaximoIngreso;
    }
}
