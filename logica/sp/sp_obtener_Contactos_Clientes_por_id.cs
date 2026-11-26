using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;

namespace logica.sp
{
    public class sp_obtener_Contactos_Clientes_por_id : Datos.ejecutorStoredProcedure
    {
        public sp_obtener_Contactos_Clientes_por_id() : base("sp_obtener_Contactos_Clientes_por_id")
        { }

        public DataTable EjecutarObtencion(int ID_Contactos_Clientes)
        {
            var listaDeParametros = new List<SqlParameter>()
            {
                new SqlParameter("@ID_Contactos_Clientes", ID_Contactos_Clientes)
            };
            return EjecutarConsultaConRetorno(ref listaDeParametros);
        }
    }
}
