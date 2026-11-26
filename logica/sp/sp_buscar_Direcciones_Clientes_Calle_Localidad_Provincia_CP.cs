using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;

namespace logica.sp
{
    public class sp_buscar_Direcciones_Clientes_Calle_Localidad_Provincia_CP : Datos.ejecutorStoredProcedure
    {

        public sp_buscar_Direcciones_Clientes_Calle_Localidad_Provincia_CP() : base("sp_buscar_Direcciones_Clientes_Calle_Localidad_Provincia_CP")
        {
        }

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
