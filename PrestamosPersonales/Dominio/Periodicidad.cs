namespace PrestamosPersonales.Dominio;

// Cada periodicidad calcula su propia fecha siguiente (polimorfismo).
public abstract class Periodicidad
{
    public abstract string Nombre { get; }
    public abstract int PeriodosPorAnio { get; }
    public abstract DateTime SiguienteFecha(DateTime fecha);

    public static Periodicidad Crear(string nombre)
    {
        if (nombre == "Semanal") return new PeriodicidadSemanal();
        if (nombre == "Quincenal") return new PeriodicidadQuincenal();
        if (nombre == "Mensual") return new PeriodicidadMensual();

        throw new ArgumentException("Periodicidad no válida: " + nombre);
    }
}

public class PeriodicidadSemanal : Periodicidad
{
    public override string Nombre => "Semanal";
    public override int PeriodosPorAnio => 52;

    public override DateTime SiguienteFecha(DateTime fecha)
    {
        return fecha.AddDays(7);
    }
}

public class PeriodicidadQuincenal : Periodicidad
{
    public override string Nombre => "Quincenal";
    public override int PeriodosPorAnio => 24;

    public override DateTime SiguienteFecha(DateTime fecha)
    {
        return fecha.AddDays(15);
    }
}

public class PeriodicidadMensual : Periodicidad
{
    public override string Nombre => "Mensual";
    public override int PeriodosPorAnio => 12;

    public override DateTime SiguienteFecha(DateTime fecha)
    {
        return fecha.AddMonths(1);
    }
}

