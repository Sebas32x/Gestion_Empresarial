using Microsoft.Data.SqlClient;

namespace logica.sp
{
    public class sp_baja_Direcciones_Clientes : Datos.ejecutorStoredProcedure
    {
        private readonly int ID_Direcciones_Clientes_a_dar_de_baja;

        public sp_baja_Direcciones_Clientes(int ID_Direcciones_Clientes) : base("sp_baja_Direcciones_Clientes")
        {
            ID_Direcciones_Clientes_a_dar_de_baja = ID_Direcciones_Clientes;
        }

        public void EjecutarBaja()
        {
            var listaDeParametros = new List<SqlParameter>()
            {
                //IN: @ID_Direcciones_Clientes
                new SqlParameter("@ID_Direcciones_Clientes", ID_Direcciones_Clientes_a_dar_de_baja)
            };

            EjecutarConsultaSinRetorno(ref listaDeParametros);
        }
    }
}
