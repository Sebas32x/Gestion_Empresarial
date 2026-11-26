using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;

namespace logica.sp
{
    public class sp_buscar_Notas_Credito_Clientes_ID_Factura_ID_Cliente_Fecha : Datos.ejecutorStoredProcedure
    {

        public sp_buscar_Notas_Credito_Clientes_ID_Factura_ID_Cliente_Fecha() : base("sp_buscar_Notas_Credito_Clientes_ID_Factura_ID_Cliente_Fecha")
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
