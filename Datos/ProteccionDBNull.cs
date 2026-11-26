namespace Datos
{
    public static class ProteccionDBNull
    {
        public static object VigilarNull(object valor)
        {
            if (valor == DBNull.Value)
            {
                return null;
            }
            else
            {
                return valor;
            }
        }
    }
}
