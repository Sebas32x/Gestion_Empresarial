using Microsoft.Data.SqlClient;
using System.Data;
namespace Datos
{
    public class ejecutorStoredProcedure : Conexion_base_de_Datos
    {
        private string nombre_de_sp;

        public ejecutorStoredProcedure(string nombre_de_sp)
        {
            this.nombre_de_sp = nombre_de_sp;
        }
        public DataTable EjecutarConsultaConRetorno()
        {
            try
            {
                using (SqlConnection cn = ObtenerConexion())
                {
                    using (SqlCommand cmd = new SqlCommand(this.nombre_de_sp, cn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable resultados = new DataTable();
                            da.Fill(resultados);
                            return resultados;
                        }
                    }
                }
            }
            catch (Exception e)
            {

                throw new Exception("[Excepcion] EjecutarStoredProcedure.EjecutarConsultaConRetorno() : " + e.Message.ToString(), e); ;
            }
        }

        public DataTable EjecutarConsultaConRetorno(ref List<SqlParameter> parametros)
        {
            try
            {
                using (SqlConnection cn = ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand(this.nombre_de_sp, cn);

                    cmd.CommandType = CommandType.StoredProcedure;

                    foreach (SqlParameter Addparametro in parametros)
                    {
                        cmd.Parameters.Add(Addparametro);
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable resultados = new DataTable();
                        da.Fill(resultados);
                        return resultados;
                    }
                }
            }
            catch (Exception e)
            {

                throw new Exception("[Excepcion] EjecutarStoredProcedure.EjecutarConsultaConRetorno() : " + e.Message.ToString(), e); ;
            }
        }
        public void EjecutarConsultaSinRetorno()
        {
            try
            {
                using (SqlConnection cn = ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand(this.nombre_de_sp, cn);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {

                throw new Exception("[Excepcion] EjecutarStoredProcedure.EjecutarConsultaSinRetorno() : " + e.Message.ToString(), e); ;
            }
        }
        public void EjecutarConsultaSinRetorno(ref List<SqlParameter> parametros)
        {
            try
            {
                using (SqlConnection cn = ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand(this.nombre_de_sp, cn);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddRange(parametros.ToArray());

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {

                throw new Exception("[Excepcion] EjecutarStoredProcedure.EjecutarConsultaSinRetorno() : " + e.Message.ToString(), e); ;
            }
        }
    }
}

