using Entidades.Modelos;
using Microsoft.Data.SqlClient;
using System.Data;

namespace logica.sp
{
    public class sp_alta_Detalle_Factura : Datos.ejecutorStoredProcedure
    {
        private Detalle_Factura modelo_a_cargar_en_bd;

        public sp_alta_Detalle_Factura(Detalle_Factura modelo) : base("sp_alta_Detalle_Factura")
        {
            modelo_a_cargar_en_bd = modelo;
        }

        public void EjecutarAlta() => EjecutarAlta(out _);

        public void EjecutarAlta(out int ID_Detalle_Factura)
        {
            ///Sale el paramtro de salida ID_Detalle_Factura
            var parametroId = new SqlParameter("@ID_Detalle_Factura", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            var listaDeParametros = new List<SqlParameter>()
            {
                //OUT: @ID_Detalle_Factura
                //IN: @ID_Factura, @ID_Producto, @Cantidad, @Unidad, @Info, @Precio_unitario
                parametroId,
                new SqlParameter("@ID_Factura", modelo_a_cargar_en_bd.ID_Factura),
                new SqlParameter("@ID_Producto", modelo_a_cargar_en_bd.ID_Producto),
                new SqlParameter("@Cantidad", modelo_a_cargar_en_bd.Cantidad),
                new SqlParameter("@Unidad", (object?)modelo_a_cargar_en_bd.Unidad ?? DBNull.Value),
                new SqlParameter("@Info", (object?)modelo_a_cargar_en_bd.Info ?? DBNull.Value),
                new SqlParameter("@Precio_unitario", modelo_a_cargar_en_bd.Precio_unitario)
            };

            EjecutarConsultaSinRetorno(ref listaDeParametros);

            ID_Detalle_Factura = (int)parametroId.Value;
        }
    }
}
