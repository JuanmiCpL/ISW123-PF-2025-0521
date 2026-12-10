using CarWashApp.Datos.Modelos;
using Microsoft.Data.SqlClient;

namespace CarWashApp.Datos.Dal
{
    public class LavadorDAL
    {
        public async Task<List<Lavador>> ObtenerActivosAsync()
        {
            var lista = new List<Lavador>();
            using var conn = ConexionBD.ObtenerConexion();
            await conn.OpenAsync();

            const string sql = "SELECT IdLavador, Nombre, Activo FROM Lavadores WHERE Activo = 1";
            using var cmd = new SqlCommand(sql, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new Lavador
                {
                    IdLavador = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Activo = reader.GetBoolean(2)
                });
            }
            return lista;
        }
    }
}