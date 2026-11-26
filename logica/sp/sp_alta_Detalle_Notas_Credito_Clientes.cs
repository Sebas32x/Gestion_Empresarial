using Entidades.Modelos;
using Microsoft.Data.SqlClient;
using System.Data;

namespace logica.sp
{
    public class sp_alta_Detalle_Notas_Credito_Clientes : Datos.ejecutorStoredProcedure
    {
        private Detalle_Notas_Credito_Clientes modelo_a_cargar_en_bd;

        public sp_alta_Detalle_Notas_Credito_Clientes(Detalle_Notas_Credito_Clientes modelo) : base("sp_alta_Detalle_Notas_Credito_Clientes")
        {
            modelo_a_cargar_en_bd = modelo;
        }

        public void EjecutarAlta() => EjecutarAlta(out _);

        public void EjecutarAlta(out int ID_Detalle_Notas_Credito_Clientes)
        {
            ///Sale el paramtro de salida ID_Detalle_Notas_Credito_Clientes
            var parametroId = new SqlParameter("@ID_Detalle_Notas_Credito_Clientes", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            var listaDeParametros = new List<SqlParameter>()
            {
                //OUT: @ID_Detalle_Notas_Credito_Clientes
                //IN: @ID_Nota_Credito_Clientes, @ID_Producto, @Cantidad, @Unidad, @Info, @Precio_unitario
                parametroId,
                new SqlParameter("@ID_Nota_Credito_Clientes", modelo_a_cargar_en_bd.ID_Nota_Credito_Clientes),
                new SqlParameter("@ID_Producto", modelo_a_cargar_en_bd.ID_Producto),
                new SqlParameter("@Cantidad", modelo_a_cargar_en_bd.Cantidad),
                new SqlParameter("@Unidad", (object?)modelo_a_cargar_en_bd.Unidad ?? DBNull.Value),
                new SqlParameter("@Info", (object?)modelo_a_cargar_en_bd.Info ?? DBNull.Value),
                new SqlParameter("@Precio_unitario", modelo_a_cargar_en_bd.Precio_unitario)
            };

            EjecutarConsultaSinRetorno(ref listaDeParametros);

            ID_Detalle_Notas_Credito_Clientes = (int)parametroId.Value;
        }
    }
}
