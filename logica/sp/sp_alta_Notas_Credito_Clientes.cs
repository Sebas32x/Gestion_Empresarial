using Entidades.Modelos;
using Microsoft.Data.SqlClient;
using System.Data;

namespace logica.sp
{
    public class sp_alta_Notas_Credito_Clientes : Datos.ejecutorStoredProcedure
    {
        private Notas_Credito_Clientes modelo_a_cargar_en_bd;

        public sp_alta_Notas_Credito_Clientes(Notas_Credito_Clientes modelo) : base("sp_alta_Notas_Credito_Clientes")
        {
            modelo_a_cargar_en_bd = modelo;
        }

        public void EjecutarAlta() => EjecutarAlta(out _);

        public void EjecutarAlta(out int ID_Nota_Credito_Clientes)  
        {
            ///Sale el paramtro de salida ID_Nota_Credito_Clientes
            var parametroId = new SqlParameter("@ID_Nota_Credito_Clientes", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            var listaDeParametros = new List<SqlParameter>()
            {
                //OUT: @ID_Nota_Credito_Clientes
                //IN: @ID_Factura, @ID_Cliente, @Fecha, @Activo
                parametroId,
                new SqlParameter("@ID_Factura", modelo_a_cargar_en_bd.ID_Factura),
                new SqlParameter("@ID_Cliente", modelo_a_cargar_en_bd.ID_Cliente),
                new SqlParameter("@Fecha", modelo_a_cargar_en_bd.Fecha),
                new SqlParameter("@Activo", modelo_a_cargar_en_bd.Activo)
            };

            EjecutarConsultaSinRetorno(ref listaDeParametros);

            ID_Nota_Credito_Clientes = (int)parametroId.Value;
        }
    }
}
