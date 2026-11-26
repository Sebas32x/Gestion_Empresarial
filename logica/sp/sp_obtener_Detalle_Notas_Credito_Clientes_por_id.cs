using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;

namespace logica.sp
{
    public class sp_obtener_Detalle_Notas_Credito_Clientes_por_id : Datos.ejecutorStoredProcedure
    {
        public sp_obtener_Detalle_Notas_Credito_Clientes_por_id() : base("sp_obtener_Detalle_Notas_Credito_Clientes_por_id")
        { }

        public DataTable EjecutarObtencion(int ID_Detalle_Notas_Credito_Clientes)
        {
            var listaDeParametros = new List<SqlParameter>()
            {
                new SqlParameter("@ID_Detalle_Notas_Credito_Clientes", ID_Detalle_Notas_Credito_Clientes)
            };
            return EjecutarConsultaConRetorno(ref listaDeParametros);
        }
    }
}
