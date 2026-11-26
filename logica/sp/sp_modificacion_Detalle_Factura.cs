using Entidades.Modelos;
using Microsoft.Data.SqlClient;

namespace logica.sp
{
    public class sp_modificacion_Detalle_Factura : Datos.ejecutorStoredProcedure
    {
        private readonly Detalle_Factura modelo_a_modificar_en_bd;

        public sp_modificacion_Detalle_Factura(Detalle_Factura modelo) : base("sp_modificacion_Detalle_Factura")
        {
            modelo_a_modificar_en_bd = modelo;
        }

        public void EjecutarModificacion()
        {
            var listaDeParametros = new List<SqlParameter>()
            {
                //IN: @ID_Detalle_Factura, @ID_Factura, @ID_Producto, @Cantidad, @Unidad, @Info, @Precio_unitario
                new SqlParameter("@ID_Detalle_Factura", modelo_a_modificar_en_bd.ID_Detalle_Factura),
                new SqlParameter("@ID_Factura", modelo_a_modificar_en_bd.ID_Factura),
                new SqlParameter("@ID_Producto", modelo_a_modificar_en_bd.ID_Producto),
                new SqlParameter("@Cantidad", modelo_a_modificar_en_bd.Cantidad),
                new SqlParameter("@Unidad", (object?)modelo_a_modificar_en_bd.Unidad ?? DBNull.Value),
                new SqlParameter("@Info", (object?)modelo_a_modificar_en_bd.Info ?? DBNull.Value),
                new SqlParameter("@Precio_unitario", modelo_a_modificar_en_bd.Precio_unitario)
            };

            EjecutarConsultaSinRetorno(ref listaDeParametros);
        }
    }
}
