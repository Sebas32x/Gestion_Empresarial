using Entidades.Modelos;
using logica.sp;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace logica.operaciones
{
    public class operaciones_Detalle_Factura
    {
        public void Alta(Detalle_Factura detalle)
        {
            ValidarOLanzar(detalle);
            new sp_alta_Detalle_Factura(detalle).EjecutarAlta();
        }

        public void Modificacion(Detalle_Factura detalle)
        {
            ValidarOLanzar(detalle);
            new sp_modificacion_Detalle_Factura(detalle).EjecutarModificacion();
        }

        public void Baja(int ID_Detalle_Factura)
        {
            new sp_baja_Detalle_Factura(ID_Detalle_Factura).EjecutarBaja();
        }

        public DataTable Listar()
        {
            /// <summary>
            /// Lista y trae todos los registros de la entidad disponibles en la base de datos.
            /// </summary>
            return new sp_listar_Detalle_Factura().EjecutarListado();
        }

        public DataTable Listar(int ID_Factura)
        {
            /// <summary>
            /// Lista y trae todos los registros de la entidad disponibles en la base de datos. Relacionados a un ID_Factura
            /// </summary>
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@ID_Factura", ID_Factura)
            };

            return new sp_listar_Detalle_Factura().EjecutarListado(ref parametros);
        }

        public Detalle_Factura ObtenerPorId(int ID_Detalle_Factura)
        {
            DataTable resultado = new sp_obtener_Detalle_Factura_por_id().EjecutarObtencion(ID_Detalle_Factura);
            DataRow fila = resultado.Rows[0];
            Detalle_Factura detalle = new();
            detalle.ConstruirDesdeDataRow(fila);

            return detalle;
        }

        public DataTable Buscar(int? ID_Factura = null, int? ID_Producto = null)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@ID_Factura", (object?)ID_Factura ?? DBNull.Value),
                new SqlParameter("@ID_Producto", (object?)ID_Producto ?? DBNull.Value)
            };

            return new sp_buscar_Detalle_Factura_ID_Factura_ID_Producto().EjecutarBusqueda(ref parametros);
        }

        private static void ValidarOLanzar(Detalle_Factura detalle)
        {
            if (!ValidadorEntidades.EsValida(detalle, out var errores))
                throw new ValidationException(string.Join(Environment.NewLine, errores));
        }
    }
}
