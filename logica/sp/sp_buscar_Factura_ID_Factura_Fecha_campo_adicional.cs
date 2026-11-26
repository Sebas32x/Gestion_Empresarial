using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;

namespace logica.sp
{
    public class sp_buscar_Factura_ID_Cliente_Fecha_campo_adicional : Datos.ejecutorStoredProcedure
    {

        public sp_buscar_Factura_ID_Cliente_Fecha_campo_adicional() : base("sp_buscar_Factura_ID_Cliente_Fecha_campo_adicional")
        { }

        public DataTable EjecutarBusqueda()
        {
            return EjecutarConsultaConRetorno();
        }
        public DataTable EjecutarBusqueda(ref List<SqlParameter> parametros)
        {
            return EjecutarConsultaConRetorno(ref parametros);
        }
    }
}
