using Microsoft.Data.Sqlite;
using PrestamosPersonales.Dominio;

namespace PrestamosPersonales.Datos;

public class ResumenEstado
{
    public string Estado { get; set; }
    public int Cantidad { get; set; }
    public decimal MontoTotal { get; set; }
}

public class PrestamoRepositorio
{
    private readonly ClienteRepositorio clientes;

    public PrestamoRepositorio(ClienteRepositorio clientes)
    {
        this.clientes = clientes;
    }

    // Guarda el préstamo y todas sus cuotas en una sola transacción.
    public void Insertar(Prestamo prestamo)
    {
        using SqliteConnection conexion = BaseDatos.Abrir();
        using SqliteTransaction transaccion = conexion.BeginTransaction();

        using (SqliteCommand comando = Comando(conexion, transaccion,
            @"INSERT INTO Prestamos (ClienteId, Monto, TasaAnual, NumeroCuotas, Periodicidad, FechaInicio, Estado)
              VALUES ($cliente, $monto, $tasa, $cuotas, $periodicidad, $fecha, $estado);
              SELECT last_insert_rowid();"))
        {
            comando.Parameters.AddWithValue("$cliente", prestamo.Cliente.Id);
            comando.Parameters.AddWithValue("$monto", (double)prestamo.Monto);
            comando.Parameters.AddWithValue("$tasa", (double)prestamo.TasaAnual);
            comando.Parameters.AddWithValue("$cuotas", prestamo.NumeroCuotas);
            comando.Parameters.AddWithValue("$periodicidad", prestamo.Periodicidad.Nombre);
            comando.Parameters.AddWithValue("$fecha", prestamo.FechaInicio.ToString("yyyy-MM-dd"));
            comando.Parameters.AddWithValue("$estado", prestamo.Estado.ToString());

            prestamo.Id = Convert.ToInt32(comando.ExecuteScalar());
        }

        foreach (Cuota cuota in prestamo.Cuotas)
        {
            using SqliteCommand comando = Comando(conexion, transaccion,
                @"INSERT INTO Cuotas (PrestamoId, Numero, FechaVencimiento, Capital, Interes, Mora, MontoPagado, Estado)
                  VALUES ($prestamo, $numero, $fecha, $capital, $interes, $mora, $pagado, $estado);
                  SELECT last_insert_rowid();");
            comando.Parameters.AddWithValue("$prestamo", prestamo.Id);
            comando.Parameters.AddWithValue("$numero", cuota.Numero);
            comando.Parameters.AddWithValue("$fecha", cuota.FechaVencimiento.ToString("yyyy-MM-dd"));
            comando.Parameters.AddWithValue("$capital", (double)cuota.Capital);
            comando.Parameters.AddWithValue("$interes", (double)cuota.Interes);
            comando.Parameters.AddWithValue("$mora", (double)cuota.Mora);
            comando.Parameters.AddWithValue("$pagado", (double)cuota.MontoPagado);
            comando.Parameters.AddWithValue("$estado", cuota.Estado.ToString());

            cuota.Id = Convert.ToInt32(comando.ExecuteScalar());
        }

        transaccion.Commit();
    }

    // Guarda el estado del préstamo, el avance de las cuotas y los pagos nuevos.
    public void Guardar(Prestamo prestamo)
    {
        using SqliteConnection conexion = BaseDatos.Abrir();
        using SqliteTransaction transaccion = conexion.BeginTransaction();

        using (SqliteCommand comando = Comando(conexion, transaccion,
            "UPDATE Prestamos SET Estado = $estado WHERE Id = $id"))
        {
            comando.Parameters.AddWithValue("$estado", prestamo.Estado.ToString());
            comando.Parameters.AddWithValue("$id", prestamo.Id);
            comando.ExecuteNonQuery();
        }

        foreach (Cuota cuota in prestamo.Cuotas)
        {
            using SqliteCommand comando = Comando(conexion, transaccion,
                "UPDATE Cuotas SET Mora = $mora, MontoPagado = $pagado, Estado = $estado WHERE Id = $id");
            comando.Parameters.AddWithValue("$mora", (double)cuota.Mora);
            comando.Parameters.AddWithValue("$pagado", (double)cuota.MontoPagado);
            comando.Parameters.AddWithValue("$estado", cuota.Estado.ToString());
            comando.Parameters.AddWithValue("$id", cuota.Id);
            comando.ExecuteNonQuery();
        }

        foreach (Pago pago in prestamo.Pagos)
        {
            if (pago.Id != 0)
                continue;

            using SqliteCommand comando = Comando(conexion, transaccion,
                @"INSERT INTO Pagos (PrestamoId, Fecha, Monto) VALUES ($prestamo, $fecha, $monto);
                  SELECT last_insert_rowid();");
            comando.Parameters.AddWithValue("$prestamo", prestamo.Id);
            comando.Parameters.AddWithValue("$fecha", pago.Fecha.ToString("yyyy-MM-dd"));
            comando.Parameters.AddWithValue("$monto", (double)pago.Monto);

            pago.Id = Convert.ToInt32(comando.ExecuteScalar());
        }

        transaccion.Commit();
    }

    public Prestamo ObtenerPorId(int id)
    {
        using SqliteConnection conexion = BaseDatos.Abrir();

        int clienteId;
        decimal monto;
        decimal tasa;
        int numeroCuotas;
        string periodicidad;
        string fechaInicio;
        string estado;

        using (SqliteCommand comando = conexion.CreateCommand())
        {
            comando.CommandText = @"SELECT ClienteId, Monto, TasaAnual, NumeroCuotas, Periodicidad, FechaInicio, Estado
                                    FROM Prestamos WHERE Id = $id";
            comando.Parameters.AddWithValue("$id", id);

            using SqliteDataReader lector = comando.ExecuteReader();
            if (!lector.Read())
                return null;

            clienteId = lector.GetInt32(0);
            monto = (decimal)lector.GetDouble(1);
            tasa = (decimal)lector.GetDouble(2);
            numeroCuotas = lector.GetInt32(3);
            periodicidad = lector.GetString(4);
            fechaInicio = lector.GetString(5);
            estado = lector.GetString(6);
        }

        Cliente cliente = clientes.ObtenerPorId(clienteId);

        Prestamo prestamo = new Prestamo(id, cliente, monto, tasa, numeroCuotas,
            Periodicidad.Crear(periodicidad), DateTime.Parse(fechaInicio), Enum.Parse<EstadoPrestamo>(estado));

        prestamo.AsignarCuotas(CargarCuotas(conexion, id));
        prestamo.AsignarPagos(CargarPagos(conexion, id));
        return prestamo;
    }

    public List<Prestamo> Listar()
    {
        return CargarPrestamos(LeerIds("SELECT Id FROM Prestamos ORDER BY Id", null));
    }

    public List<Prestamo> ListarPorEstado(EstadoPrestamo estado)
    {
        return CargarPrestamos(LeerIds("SELECT Id FROM Prestamos WHERE Estado = $valor ORDER BY Id", estado.ToString()));
    }

    public List<Prestamo> ListarPorCliente(int clienteId)
    {
        return CargarPrestamos(LeerIds("SELECT Id FROM Prestamos WHERE ClienteId = $valor ORDER BY Id", clienteId));
    }

    public bool ClienteTieneMora(int clienteId)
    {
        return ContarPrestamos(clienteId, "'EnMora'") > 0;
    }

    public bool ClienteTienePrestamosVigentes(int clienteId)
    {
        return ContarPrestamos(clienteId, "'Activo', 'EnMora'") > 0;
    }

    // Reporte: cantidad y monto otorgado por cada estado.
    public List<ResumenEstado> ResumenPorEstado()
    {
        List<ResumenEstado> resumen = new List<ResumenEstado>();

        using SqliteConnection conexion = BaseDatos.Abrir();
        using SqliteCommand comando = conexion.CreateCommand();

        comando.CommandText = "SELECT Estado, COUNT(*), SUM(Monto) FROM Prestamos GROUP BY Estado ORDER BY Estado";

        using SqliteDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            ResumenEstado fila = new ResumenEstado();
            fila.Estado = lector.GetString(0);
            fila.Cantidad = lector.GetInt32(1);
            fila.MontoTotal = (decimal)lector.GetDouble(2);
            resumen.Add(fila);
        }

        return resumen;
    }

    public decimal TotalPorCobrar()
    {
        return SumaDecimal(@"SELECT COALESCE(SUM(c.Capital + c.Interes + c.Mora - c.MontoPagado), 0)
                             FROM Cuotas c
                             JOIN Prestamos p ON p.Id = c.PrestamoId
                             WHERE p.Estado IN ('Activo', 'EnMora')");
    }

    public decimal TotalCobrado()
    {
        return SumaDecimal("SELECT COALESCE(SUM(Monto), 0) FROM Pagos");
    }

    private decimal SumaDecimal(string sql)
    {
        using SqliteConnection conexion = BaseDatos.Abrir();
        using SqliteCommand comando = conexion.CreateCommand();

        comando.CommandText = sql;
        return Convert.ToDecimal(comando.ExecuteScalar());
    }

    private int ContarPrestamos(int clienteId, string estados)
    {
        using SqliteConnection conexion = BaseDatos.Abrir();
        using SqliteCommand comando = conexion.CreateCommand();

        comando.CommandText = "SELECT COUNT(*) FROM Prestamos WHERE ClienteId = $cliente AND Estado IN (" + estados + ")";
        comando.Parameters.AddWithValue("$cliente", clienteId);

        return Convert.ToInt32(comando.ExecuteScalar());
    }

    private List<int> LeerIds(string sql, object valor)
    {
        List<int> ids = new List<int>();

        using SqliteConnection conexion = BaseDatos.Abrir();
        using SqliteCommand comando = conexion.CreateCommand();

        comando.CommandText = sql;
        if (valor != null)
            comando.Parameters.AddWithValue("$valor", valor);

        using SqliteDataReader lector = comando.ExecuteReader();
        while (lector.Read())
            ids.Add(lector.GetInt32(0));

        return ids;
    }

    private List<Prestamo> CargarPrestamos(List<int> ids)
    {
        List<Prestamo> lista = new List<Prestamo>();

        foreach (int id in ids)
            lista.Add(ObtenerPorId(id));

        return lista;
    }

    private List<Cuota> CargarCuotas(SqliteConnection conexion, int prestamoId)
    {
        List<Cuota> lista = new List<Cuota>();

        using SqliteCommand comando = conexion.CreateCommand();
        comando.CommandText = @"SELECT Id, Numero, FechaVencimiento, Capital, Interes, Mora, MontoPagado, Estado
                                FROM Cuotas WHERE PrestamoId = $id ORDER BY Numero";
        comando.Parameters.AddWithValue("$id", prestamoId);

        using SqliteDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            lista.Add(new Cuota(
                lector.GetInt32(0),
                lector.GetInt32(1),
                DateTime.Parse(lector.GetString(2)),
                (decimal)lector.GetDouble(3),
                (decimal)lector.GetDouble(4),
                (decimal)lector.GetDouble(5),
                (decimal)lector.GetDouble(6),
                Enum.Parse<EstadoCuota>(lector.GetString(7))));
        }

        return lista;
    }

    private List<Pago> CargarPagos(SqliteConnection conexion, int prestamoId)
    {
        List<Pago> lista = new List<Pago>();

        using SqliteCommand comando = conexion.CreateCommand();
        comando.CommandText = "SELECT Id, Fecha, Monto FROM Pagos WHERE PrestamoId = $id ORDER BY Id";
        comando.Parameters.AddWithValue("$id", prestamoId);

        using SqliteDataReader lector = comando.ExecuteReader();
        while (lector.Read())
        {
            lista.Add(new Pago(
                lector.GetInt32(0),
                prestamoId,
                DateTime.Parse(lector.GetString(1)),
                (decimal)lector.GetDouble(2)));
        }

        return lista;
    }

    private static SqliteCommand Comando(SqliteConnection conexion, SqliteTransaction transaccion, string sql)
    {
        SqliteCommand comando = conexion.CreateCommand();
        comando.Transaction = transaccion;
        comando.CommandText = sql;
        return comando;
    }
}
