using Microsoft.Data.Sqlite;

namespace PrestamosPersonales.Datos;

public static class BaseDatos
{
    private const string CadenaConexion = "Data Source=prestamos.db";

    public static SqliteConnection Abrir()
    {
        SqliteConnection conexion = new SqliteConnection(CadenaConexion);
        conexion.Open();

        // SQLite no valida las llaves foráneas si no se activa esta opción.
        using SqliteCommand comando = conexion.CreateCommand();
        comando.CommandText = "PRAGMA foreign_keys = ON;";
        comando.ExecuteNonQuery();

        return conexion;
    }

    public static void Crear()
    {
        using SqliteConnection conexion = Abrir();
        using SqliteCommand comando = conexion.CreateCommand();

        comando.CommandText = @"
            CREATE TABLE IF NOT EXISTS Clientes (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Nombre TEXT NOT NULL,
                Cedula TEXT NOT NULL UNIQUE,
                Telefono TEXT NOT NULL,
                IngresoMensual REAL NOT NULL CHECK (IngresoMensual > 0),
                Activo INTEGER NOT NULL DEFAULT 1
            );

            CREATE TABLE IF NOT EXISTS Prestamos (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                ClienteId INTEGER NOT NULL,
                Monto REAL NOT NULL CHECK (Monto > 0),
                TasaAnual REAL NOT NULL,
                NumeroCuotas INTEGER NOT NULL,
                Periodicidad TEXT NOT NULL,
                FechaInicio TEXT NOT NULL,
                Estado TEXT NOT NULL,
                FOREIGN KEY (ClienteId) REFERENCES Clientes(Id)
            );

            CREATE TABLE IF NOT EXISTS Cuotas (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                PrestamoId INTEGER NOT NULL,
                Numero INTEGER NOT NULL,
                FechaVencimiento TEXT NOT NULL,
                Capital REAL NOT NULL,
                Interes REAL NOT NULL,
                Mora REAL NOT NULL DEFAULT 0,
                MontoPagado REAL NOT NULL DEFAULT 0,
                Estado TEXT NOT NULL,
                FOREIGN KEY (PrestamoId) REFERENCES Prestamos(Id)
            );

            CREATE TABLE IF NOT EXISTS Pagos (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                PrestamoId INTEGER NOT NULL,
                Fecha TEXT NOT NULL,
                Monto REAL NOT NULL CHECK (Monto > 0),
                FOREIGN KEY (PrestamoId) REFERENCES Prestamos(Id)
            );";

        comando.ExecuteNonQuery();
    }
}
