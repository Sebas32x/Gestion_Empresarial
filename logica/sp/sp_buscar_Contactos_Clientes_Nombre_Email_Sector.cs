using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;

namespace logica.sp
{
    public class sp_buscar_Contactos_Clientes_Nombre_Email_Sector : Datos.ejecutorStoredProcedure
    {

        public sp_buscar_Contactos_Clientes_Nombre_Email_Sector() : base("sp_buscar_Contactos_Clientes_Nombre_Email_Sector")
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
