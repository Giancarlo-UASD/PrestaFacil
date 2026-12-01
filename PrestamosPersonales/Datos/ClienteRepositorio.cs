using Microsoft.Data.Sqlite;
using PrestamosPersonales.Dominio;

namespace PrestamosPersonales.Datos;

public class ClienteRepositorio
{
    private const string Columnas = "Id, Nombre, Cedula, Telefono, IngresoMensual, Activo";

    public void Insertar(Cliente cliente)
    {
        if (ExisteCedula(cliente.Cedula, 0))
            throw new InvalidOperationException("Ya existe un cliente con esa cédula.");

        using SqliteConnection conexion = BaseDatos.Abrir();
        using SqliteCommand comando = conexion.CreateCommand();

        comando.CommandText = @"INSERT INTO Clientes (Nombre, Cedula, Telefono, IngresoMensual, Activo)
                                VALUES ($nombre, $cedula, $telefono, $ingreso, $activo);
                                SELECT last_insert_rowid();";
        comando.Parameters.AddWithValue("$nombre", cliente.Nombre);
        comando.Parameters.AddWithValue("$cedula", cliente.Cedula);
        comando.Parameters.AddWithValue("$telefono", cliente.Telefono);
        comando.Parameters.AddWithValue("$ingreso", (double)cliente.IngresoMensual);
        comando.Parameters.AddWithValue("$activo", cliente.Activo ? 1 : 0);

        cliente.Id = Convert.ToInt32(comando.ExecuteScalar());
    }

    public void Actualizar(Cliente cliente)
    {
        if (ExisteCedula(cliente.Cedula, cliente.Id))
            throw new InvalidOperationException("Ya existe otro cliente con esa cédula.");

        using SqliteConnection conexion = BaseDatos.Abrir();
        using SqliteCommand comando = conexion.CreateCommand();

        comando.CommandText = @"UPDATE Clientes
                                SET Nombre = $nombre, Cedula = $cedula, Telefono = $telefono,
                                    IngresoMensual = $ingreso, Activo = $activo
                                WHERE Id = $id";
        comando.Parameters.AddWithValue("$nombre", cliente.Nombre);
        comando.Parameters.AddWithValue("$cedula", cliente.Cedula);
        comando.Parameters.AddWithValue("$telefono", cliente.Telefono);
        comando.Parameters.AddWithValue("$ingreso", (double)cliente.IngresoMensual);
        comando.Parameters.AddWithValue("$activo", cliente.Activo ? 1 : 0);
        comando.Parameters.AddWithValue("$id", cliente.Id);

        comando.ExecuteNonQuery();
    }

    public Cliente ObtenerPorId(int id)
    {
        using SqliteConnection conexion = BaseDatos.Abrir();
        using SqliteCommand comando = conexion.CreateCommand();

        comando.CommandText = "SELECT " + Columnas + " FROM Clientes WHERE Id = $id";
        comando.Parameters.AddWithValue("$id", id);

        using SqliteDataReader lector = comando.ExecuteReader();
        if (lector.Read())
            return Leer(lector);

        return null;
    }

    public List<Cliente> Listar()
    {
        using SqliteConnection conexion = BaseDatos.Abrir();
        using SqliteCommand comando = conexion.CreateCommand();

        comando.CommandText = "SELECT " + Columnas + " FROM Clientes ORDER BY Nombre";
        return LeerLista(comando);
    }

    public List<Cliente> BuscarPorNombre(string texto)
    {
        using SqliteConnection conexion = BaseDatos.Abrir();
        using SqliteCommand comando = conexion.CreateCommand();

        comando.CommandText = "SELECT " + Columnas + " FROM Clientes WHERE Nombre LIKE $texto ORDER BY Nombre";
        comando.Parameters.AddWithValue("$texto", "%" + texto + "%");
        return LeerLista(comando);
    }

    private bool ExisteCedula(string cedula, int idExcluido)
    {
        using SqliteConnection conexion = BaseDatos.Abrir();
        using SqliteCommand comando = conexion.CreateCommand();

        comando.CommandText = "SELECT COUNT(*) FROM Clientes WHERE Cedula = $cedula AND Id <> $id";
        comando.Parameters.AddWithValue("$cedula", cedula);
        comando.Parameters.AddWithValue("$id", idExcluido);

        return Convert.ToInt32(comando.ExecuteScalar()) > 0;
    }

    private List<Cliente> LeerLista(SqliteCommand comando)
    {
        List<Cliente> lista = new List<Cliente>();

        using SqliteDataReader lector = comando.ExecuteReader();
        while (lector.Read())
            lista.Add(Leer(lector));

        return lista;
    }

    private Cliente Leer(SqliteDataReader lector)
    {
        return new Cliente(
            lector.GetInt32(0),
            lector.GetString(1),
            lector.GetString(2),
            lector.GetString(3),
            (decimal)lector.GetDouble(4),
            lector.GetInt32(5) == 1);
    }
}
