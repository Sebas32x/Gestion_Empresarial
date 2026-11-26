using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;

namespace logica.sp
{
    public class sp_obtener_Factura_Ventas_por_id : Datos.ejecutorStoredProcedure
    {
        public sp_obtener_Factura_Ventas_por_id() : base("sp_obtener_Factura_Ventas_por_id")
        { }

        public DataTable EjecutarObtencion(int ID_Factura)
        {
            var listaDeParametros = new List<SqlParameter>()
            {
                new SqlParameter("@ID_Factura", ID_Factura)
            };
            return EjecutarConsultaConRetorno(ref listaDeParametros);
        }
    }
}
