using Microsoft.Data.SqlClient;

namespace logica.sp
{
    public class sp_baja_Clientes : Datos.ejecutorStoredProcedure
    {
        private readonly int ID_Cliente_a_dar_de_baja;

        public sp_baja_Clientes(int ID_Cliente) : base("sp_baja_Clientes")
        {
            ID_Cliente_a_dar_de_baja = ID_Cliente;
        }

        public void EjecutarBaja()
        {
            var listaDeParametros = new List<SqlParameter>()
            {
                //IN: @ID_Cliente
                new SqlParameter("@ID_Cliente", ID_Cliente_a_dar_de_baja)
            };

            EjecutarConsultaSinRetorno(ref listaDeParametros);
        }
    }
}
