using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;

namespace logica.sp
{
    public class sp_obtener_Direcciones_Clientes_por_id : Datos.ejecutorStoredProcedure
    {
        public sp_obtener_Direcciones_Clientes_por_id() : base("sp_obtener_Direcciones_Clientes_por_id")
        { }

        public DataTable EjecutarObtencion(int ID_Direcciones_Clientes)
        {
            var listaDeParametros = new List<SqlParameter>()
            {
                new SqlParameter("@ID_Direcciones_Clientes", ID_Direcciones_Clientes)
            };
            return EjecutarConsultaConRetorno(ref listaDeParametros);
        }
    }
}
