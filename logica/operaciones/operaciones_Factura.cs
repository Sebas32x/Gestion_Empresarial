using Entidades.Modelos;
using logica.sp;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace logica.operaciones
{
    public class operaciones_Factura
    {
        public void Alta(Factura factura)
        {
            ValidarOLanzar(factura);
            new sp_alta_Factura(factura).EjecutarAlta();
        }

        public void Modificacion(Factura factura)
        {
            ValidarOLanzar(factura);
            new sp_modificacion_Factura(factura).EjecutarModificacion();
        }

        public void Baja(int ID_Factura)
        {
            new sp_baja_Factura(ID_Factura).EjecutarBaja();
        }

        public DataTable Listar()
        {
            /// <summary>
            /// Lista y trae todos los registros de la entidad disponibles en la base de datos.
            /// </summary>
            return new sp_listar_Factura().EjecutarListado();
        }

        public DataTable Listar(int ID_Cliente)
        {
            /// <summary>
            /// Lista y trae todos los registros de la entidad disponibles en la base de datos. Relacionados a un ID_Cliente
            /// </summary>
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@ID_Cliente", ID_Cliente)
            };

            return new sp_listar_Factura().EjecutarListado(ref parametros);
        }

        public Factura ObtenerPorId(int ID_Factura)
        {
            DataTable resultado = new sp_obtener_Factura_por_id().EjecutarObtencion(ID_Factura);
            DataRow fila = resultado.Rows[0];
            Factura factura = new();
            factura.ConstruirDesdeDataRow(fila);

            return factura;
        }

        public DataTable ObtenerProductosFacturados(int ID_Factura)
        {
            return(new sp_obtener_productos_de_facturas().EjecutarObtencion(ID_Factura));
        }

        public DataTable Buscar(int? ID_Cliente = null, DateTime? Fecha = null, string? campo_adicional = null)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@ID_Cliente", (object?)ID_Cliente ?? DBNull.Value),
                new SqlParameter("@Fecha", (object?)Fecha ?? DBNull.Value),
                new SqlParameter("@campo_adicional", (object?)campo_adicional ?? DBNull.Value)
            };

            return new sp_buscar_Factura_ID_Cliente_Fecha_campo_adicional().EjecutarBusqueda(ref parametros);
        }

        private static void ValidarOLanzar(Factura factura)
        {
            if (!ValidadorEntidades.EsValida(factura, out var errores))
                throw new ValidationException(string.Join(Environment.NewLine, errores));
        }
    }
}
