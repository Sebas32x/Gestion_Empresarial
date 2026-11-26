using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
namespace logica.sp
{
    public class sp_listar_Detalle_Notas_Credito_Clientes : Datos.ejecutorStoredProcedure
    {

        public sp_listar_Detalle_Notas_Credito_Clientes() : base("sp_listar_Detalle_Notas_Credito_Clientes")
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
