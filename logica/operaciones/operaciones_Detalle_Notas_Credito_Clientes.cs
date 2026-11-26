using Entidades.Modelos;
using logica.sp;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace logica.operaciones
{
    public class operaciones_Detalle_Notas_Credito_Clientes
    {
        public void Alta(Detalle_Notas_Credito_Clientes detalle)
        {
            ValidarOLanzar(detalle);
            new sp_alta_Detalle_Notas_Credito_Clientes(detalle).EjecutarAlta();
        }

        public void Modificacion(Detalle_Notas_Credito_Clientes detalle)
        {
            ValidarOLanzar(detalle);
            new sp_modificacion_Detalle_Notas_Credito_Clientes(detalle).EjecutarModificacion();
        }

        /// <summary>
        /// Baja física: la tabla de detalle no tiene columna Activo.
        /// </summary>
        public void Baja(int ID_Detalle_Notas_Credito_Clientes)
        {
            new sp_baja_Detalle_Notas_Credito_Clientes(ID_Detalle_Notas_Credito_Clientes).EjecutarBaja();
        }

        public DataTable Listar()
        {
            /// <summary>
            /// Lista y trae todos los registros de la entidad disponibles en la base de datos.
            /// </summary>
            return new sp_listar_Detalle_Notas_Credito_Clientes().EjecutarListado();
        }

        /// <summary>
        /// Lista las líneas de una nota de crédito.
        /// </summary>
        public DataTable Listar(int ID_Nota_Credito_Clientes)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@ID_Nota_Credito_Clientes", ID_Nota_Credito_Clientes)
            };

            return new sp_listar_Detalle_Notas_Credito_Clientes().EjecutarListado(ref parametros);
        }

        /// <summary>
        /// Busca líneas por ID_Nota_Credito_Clientes y/o ID_Producto.
        /// Los filtros en null no se aplican.
        /// </summary>
        public DataTable Buscar(int? ID_Nota_Credito_Clientes = null, int? ID_Producto = null)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@ID_Nota_Credito_Clientes", (object?)ID_Nota_Credito_Clientes ?? DBNull.Value),
                new SqlParameter("@ID_Producto", (object?)ID_Producto ?? DBNull.Value)
            };

            return new sp_buscar_Detalle_Notas_Credito_Clientes_ID_Nota_Credito_Clientes_ID_Producto().EjecutarBusqueda(ref parametros);
        }

        public Detalle_Notas_Credito_Clientes ObtenerPorId(int ID_Detalle_Notas_Credito_Clientes)
        {
            DataTable resultado = new sp_obtener_Detalle_Notas_Credito_Clientes_por_id().EjecutarObtencion(ID_Detalle_Notas_Credito_Clientes);
            DataRow fila = resultado.Rows[0];
            Detalle_Notas_Credito_Clientes detalle = new();
            detalle.ConstruirDesdeDataRow(fila);

            return detalle;
        }

        private static void ValidarOLanzar(Detalle_Notas_Credito_Clientes detalle)
        {
            if (!ValidadorEntidades.EsValida(detalle, out var errores))
                throw new ValidationException(string.Join(Environment.NewLine, errores));
        }
    }
}
