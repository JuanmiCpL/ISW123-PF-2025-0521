using Microsoft.Data.SqlClient;

namespace CarWashApp.Datos.Dal
{
    public static class ConexionBD
    {
        private static readonly string _cadenaConexion =
            "Server=.;Database=CarWashDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection ObtenerConexion() => new SqlConnection(_cadenaConexion);
    }
}