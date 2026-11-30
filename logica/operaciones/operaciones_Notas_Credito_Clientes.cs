using Entidades.Modelos;
using logica.sp;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace logica.operaciones
{
    public class operaciones_Notas_Credito_Clientes
    {
        public void Alta(Notas_Credito_Clientes nota)
        {
            ValidarOLanzar(nota);
            new sp_alta_Notas_Credito_Clientes(nota).EjecutarAlta();
        }
        public void Alta(Notas_Credito_Clientes nota, out int ID_Nota_Credito_Resultante)
        {
            ValidarOLanzar(nota);
            new sp_alta_Notas_Credito_Clientes(nota).EjecutarAlta(out ID_Nota_Credito_Resultante);
        }
        public void Modificacion(Notas_Credito_Clientes nota)
        {
            ValidarOLanzar(nota);
            new sp_modificacion_Notas_Credito_Clientes(nota).EjecutarModificacion();
        }

        /// <summary>
        /// Baja lógica (Activo = 0).
        /// </summary>
        public void Baja(int ID_Nota_Credito_Clientes)
        {
            new sp_baja_Notas_Credito_Clientes(ID_Nota_Credito_Clientes).EjecutarBaja();
        }

        public DataTable Listar(bool solo_activos = true)
        {
            /// <summary>
            /// Lista y trae todos los registros de la entidad disponibles en la base de datos.
            /// </summary>
            if (solo_activos == true)
            {
                List<SqlParameter> parametros = new List<SqlParameter>
                {
                    new SqlParameter("@Activo", 1)
                };

                return new sp_listar_Notas_Credito_Clientes().EjecutarListado(ref parametros);
            }
            else
            {
                return new sp_listar_Notas_Credito_Clientes().EjecutarListado();
            }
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

            return new sp_listar_Notas_Credito_Clientes().EjecutarListado(ref parametros);
        }

        /// <summary>
        /// Busca notas de crédito por ID_Factura, ID_Cliente y/o Fecha.
        /// Los filtros en null no se aplican.
        /// </summary>
        public DataTable Buscar(int? ID_Factura = null, int? ID_Cliente = null, DateTime? Fecha = null)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                new SqlParameter("@ID_Factura", (object?)ID_Factura ?? DBNull.Value),
                new SqlParameter("@ID_Cliente", (object?)ID_Cliente ?? DBNull.Value),
                new SqlParameter("@Fecha", (object?)Fecha ?? DBNull.Value)
            };

            return new sp_buscar_Notas_Credito_Clientes_ID_Factura_ID_Cliente_Fecha().EjecutarBusqueda(ref parametros);
        }

        public Notas_Credito_Clientes ObtenerPorId(int ID_Nota_Credito_Clientes)
        {
            DataTable resultado = new sp_obtener_Notas_Credito_Clientes_por_id().EjecutarObtencion(ID_Nota_Credito_Clientes);
            DataRow fila = resultado.Rows[0];
            Notas_Credito_Clientes nota = new();
            nota.ConstruirDesdeDataRow(fila);

            return nota;
        }

        private static void ValidarOLanzar(Notas_Credito_Clientes nota)
        {
            if (!ValidadorEntidades.EsValida(nota, out var errores))
                throw new ValidationException(string.Join(Environment.NewLine, errores));
        }
    }
}
