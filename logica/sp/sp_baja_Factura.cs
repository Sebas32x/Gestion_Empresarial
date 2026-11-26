using Microsoft.Data.SqlClient;

namespace logica.sp
{
    /// Baja física (DELETE). Falla por FK si la factura tiene detalle o notas de crédito.
    public class sp_baja_Factura : Datos.ejecutorStoredProcedure
    {
        private readonly int ID_Factura_a_dar_de_baja;

        public sp_baja_Factura(int ID_Factura) : base("sp_baja_Factura")
        {
            ID_Factura_a_dar_de_baja = ID_Factura;
        }

        public void EjecutarBaja()
        {
            var listaDeParametros = new List<SqlParameter>()
            {
                //IN: @ID_Factura
                new SqlParameter("@ID_Factura", ID_Factura_a_dar_de_baja)
            };

            EjecutarConsultaSinRetorno(ref listaDeParametros);
        }
    }
}
