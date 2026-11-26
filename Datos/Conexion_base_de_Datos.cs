using Microsoft.Data.SqlClient;

namespace Datos
{
    public abstract class Conexion_base_de_Datos
    {
        private readonly string cadena =
           "Server=localhost;Database=Gestion_empresarial;Trusted_Connection=True;TrustServerCertificate=True;";

        public SqlConnection ObtenerConexion()
        {
            SqlConnection cn = new SqlConnection(cadena);
            cn.Open();
            return cn;
        }
    }
}
