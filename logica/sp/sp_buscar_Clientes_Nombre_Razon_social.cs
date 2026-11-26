using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;

namespace logica.sp
{
    public class sp_buscar_Clientes_Nombre_Razon_social : Datos.ejecutorStoredProcedure
    {

        public sp_buscar_Clientes_Nombre_Razon_social() : base("sp_buscar_Clientes_Nombre_Razon_social")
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
