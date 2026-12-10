namespace CarWashApp.Utilidades
{
    [AttributeUsage(AttributeTargets.Property)]
    public class ColumnaAttribute : Attribute
    {
        public string Encabezado { get; }

        public ColumnaAttribute(string encabezado)
        {
            Encabezado = encabezado;
        }
    }
}