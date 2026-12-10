using CarWashApp.Datos.Modelos;
using Microsoft.Data.SqlClient;

namespace CarWashApp.Datos.Dal
{
    public class TurnoDAL
    {
        public async Task<List<Turno>> ObtenerTodosAsync()
        {
            var lista = new List<Turno>();
            using var conn = ConexionBD.ObtenerConexion();
            await conn.OpenAsync();

            const string sql = @"SELECT CodigoTurno, Placa, Cliente, TipoVehiculo, 
                                        TipoServicio, IdLavador, Estado, PrecioBase, FechaRegistro 
                                 FROM Turnos";
            using var cmd = new SqlCommand(sql, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                string tipoServicio = reader.GetString(4);
                var tipoVehiculo = (TipoVehiculo)reader.GetInt32(3);
                string placa = reader.GetString(1);
                decimal precioBase = reader.GetDecimal(7);

                ServicioLavado servicio = tipoServicio == "LavadoCompleto"
                    ? new LavadoCompleto { Placa = placa, TipoVehiculo = tipoVehiculo, PrecioBase = precioBase }
                    : new LavadoSencillo { Placa = placa, TipoVehiculo = tipoVehiculo, PrecioBase = precioBase };

                lista.Add(new Turno
                {
                    CodigoTurno = reader.GetString(0),
                    Cliente = reader.GetString(2),
                    Servicio = servicio,
                    IdLavador = reader.GetInt32(5),
                    Estado = (EstadoTurno)reader.GetInt32(6),
                    FechaRegistro = reader.GetDateTime(8)
                });
            }
            return lista;
        }

        public async Task InsertarAsync(Turno turno)
        {
            using var conn = ConexionBD.ObtenerConexion();
            await conn.OpenAsync();

            const string sql = @"INSERT INTO Turnos (CodigoTurno, Placa, Cliente, TipoVehiculo, TipoServicio, IdLavador, Estado, PrecioBase, FechaRegistro)
                                 VALUES (@CodigoTurno, @Placa, @Cliente, @TipoVehiculo, @TipoServicio, @IdLavador, @Estado, @PrecioBase, @FechaRegistro)";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CodigoTurno", turno.CodigoTurno);
            cmd.Parameters.AddWithValue("@Placa", turno.Servicio.Placa);
            cmd.Parameters.AddWithValue("@Cliente", turno.Cliente);
            cmd.Parameters.AddWithValue("@TipoVehiculo", (int)turno.Servicio.TipoVehiculo);
            cmd.Parameters.AddWithValue("@TipoServicio", turno.Servicio.NombreServicio);
            cmd.Parameters.AddWithValue("@IdLavador", turno.IdLavador);
            cmd.Parameters.AddWithValue("@Estado", (int)turno.Estado);
            cmd.Parameters.AddWithValue("@PrecioBase", turno.Servicio.PrecioBase);
            cmd.Parameters.AddWithValue("@FechaRegistro", turno.FechaRegistro);

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task ActualizarEstadoAsync(string codigoTurno, EstadoTurno nuevoEstado)
        {
            using var conn = ConexionBD.ObtenerConexion();
            await conn.OpenAsync();

            const string sql = "UPDATE Turnos SET Estado = @Estado WHERE CodigoTurno = @CodigoTurno";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Estado", (int)nuevoEstado);
            cmd.Parameters.AddWithValue("@CodigoTurno", codigoTurno);

            await cmd.ExecuteNonQueryAsync();
        }
    }
}