using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;

namespace logica.sp
{
    public class sp_obtener_productos_de_facturas : Datos.ejecutorStoredProcedure
    {
        public sp_obtener_productos_de_facturas() : base("sp_obtener_productos_de_facturas")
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