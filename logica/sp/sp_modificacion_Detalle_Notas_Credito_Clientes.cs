using Entidades.Modelos;
using Microsoft.Data.SqlClient;

namespace logica.sp
{
    public class sp_modificacion_Detalle_Notas_Credito_Clientes : Datos.ejecutorStoredProcedure
    {
        private readonly Detalle_Notas_Credito_Clientes modelo_a_modificar_en_bd;

        public sp_modificacion_Detalle_Notas_Credito_Clientes(Detalle_Notas_Credito_Clientes modelo) : base("sp_modificacion_Detalle_Notas_Credito_Clientes")
        {
            modelo_a_modificar_en_bd = modelo;
        }

        public void EjecutarModificacion()
        {
            var listaDeParametros = new List<SqlParameter>()
            {
                //IN: @ID_Detalle_Notas_Credito_Clientes, @ID_Nota_Credito_Clientes, @ID_Producto, @Cantidad, @Unidad, @Info, @Precio_unitario
                new SqlParameter("@ID_Detalle_Notas_Credito_Clientes", modelo_a_modificar_en_bd.ID_Detalle_Notas_Credito_Clientes),
                new SqlParameter("@ID_Nota_Credito_Clientes", modelo_a_modificar_en_bd.ID_Nota_Credito_Clientes),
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
