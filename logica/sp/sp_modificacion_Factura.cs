using Entidades.Modelos;
using Microsoft.Data.SqlClient;

namespace logica.sp
{
    public class sp_modificacion_Factura : Datos.ejecutorStoredProcedure
    {
        private readonly Factura modelo_a_modificar_en_bd;

        public sp_modificacion_Factura(Factura modelo) : base("sp_modificacion_Factura")
        {
            modelo_a_modificar_en_bd = modelo;
        }

        public void EjecutarModificacion()
        {
            var listaDeParametros = new List<SqlParameter>()
            {
                //IN: @ID_Factura, @ID_Cliente, @campo_adicional, @Fecha
                new SqlParameter("@ID_Factura", modelo_a_modificar_en_bd.ID_Factura),
                new SqlParameter("@ID_Cliente", modelo_a_modificar_en_bd.ID_Cliente),
                new SqlParameter("@campo_adicional", (object?)modelo_a_modificar_en_bd.campo_adicional ?? "RELLENO"),
                new SqlParameter("@Fecha", modelo_a_modificar_en_bd.Fecha)
            };

            EjecutarConsultaSinRetorno(ref listaDeParametros);
        }
    }
}
