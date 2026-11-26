using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;

namespace logica.sp
{
    public class sp_buscar_Detalle_Notas_Credito_Clientes_ID_Nota_Credito_Clientes_ID_Producto : Datos.ejecutorStoredProcedure
    {

        public sp_buscar_Detalle_Notas_Credito_Clientes_ID_Nota_Credito_Clientes_ID_Producto() : base("sp_buscar_Detalle_Notas_Credito_Clientes_ID_Nota_Credito_Clientes_ID_Producto")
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
