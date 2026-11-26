using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
namespace logica.sp
{
    public class sp_listar_Detalle_Factura : Datos.ejecutorStoredProcedure
    {

        public sp_listar_Detalle_Factura() : base("sp_listar_Detalle_Factura")
        { }

        public DataTable EjecutarListado()
        {
            return EjecutarConsultaConRetorno();
        }
        public DataTable EjecutarListado(ref List<SqlParameter> parametros)
        {
            return EjecutarConsultaConRetorno(ref parametros);
        }
    }
}
