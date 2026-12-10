using CarWashApp.Datos.Modelos;
using Microsoft.Data.SqlClient;

namespace CarWashApp.Datos.Dal
{
    public class CobroDAL
    {
        public async Task RegistrarCobroAsync(ComprobanteCobro comprobante)
        {
            using var conn = ConexionBD.ObtenerConexion();
            await conn.OpenAsync();

            const string sql = @"INSERT INTO Cobros (CodigoTurno, Subtotal, Descuento, Total, FechaCobro)
                                 VALUES (@CodigoTurno, @Subtotal, @Descuento, @Total, @FechaCobro);
                                 UPDATE Turnos SET Estado = @EstadoCobrado WHERE CodigoTurno = @CodigoTurno;";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CodigoTurno", comprobante.CodigoTurno);
            cmd.Parameters.AddWithValue("@Subtotal", comprobante.Subtotal);
            cmd.Parameters.AddWithValue("@Descuento", comprobante.Descuento);
            cmd.Parameters.AddWithValue("@Total", comprobante.Total);
            cmd.Parameters.AddWithValue("@FechaCobro", comprobante.FechaCobro);
            cmd.Parameters.AddWithValue("@EstadoCobrado", (int)EstadoTurno.Cobrado);

            await cmd.ExecuteNonQueryAsync();
        }
    }
}