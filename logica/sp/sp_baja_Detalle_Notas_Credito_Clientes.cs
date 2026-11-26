using Microsoft.Data.SqlClient;

namespace logica.sp
{
    /// Baja física (DELETE).
    public class sp_baja_Detalle_Notas_Credito_Clientes : Datos.ejecutorStoredProcedure
    {
        private readonly int ID_Detalle_a_dar_de_baja;

        public sp_baja_Detalle_Notas_Credito_Clientes(int ID_Detalle_Notas_Credito_Clientes) : base("sp_baja_Detalle_Notas_Credito_Clientes")
        {
            ID_Detalle_a_dar_de_baja = ID_Detalle_Notas_Credito_Clientes;
        }

        public void EjecutarBaja()
        {
            var listaDeParametros = new List<SqlParameter>()
            {
                //IN: @ID_Detalle_Notas_Credito_Clientes
                new SqlParameter("@ID_Detalle_Notas_Credito_Clientes", ID_Detalle_a_dar_de_baja)
            };

            EjecutarConsultaSinRetorno(ref listaDeParametros);
        }
    }
}
