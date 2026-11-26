using Microsoft.Data.SqlClient;

namespace logica.sp
{
    /// Baja física (DELETE).
    public class sp_baja_Detalle_Factura : Datos.ejecutorStoredProcedure
    {
        private readonly int ID_Detalle_a_dar_de_baja;

        public sp_baja_Detalle_Factura(int ID_Detalle_Factura) : base("sp_baja_Detalle_Factura")
        {
            ID_Detalle_a_dar_de_baja = ID_Detalle_Factura;
        }

        public void EjecutarBaja()
        {
            var listaDeParametros = new List<SqlParameter>()
            {
                //IN: @ID_Detalle_Factura
                new SqlParameter("@ID_Detalle_Factura", ID_Detalle_a_dar_de_baja)
            };

            EjecutarConsultaSinRetorno(ref listaDeParametros);
        }
    }
}
