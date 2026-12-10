namespace CarWashApp.Utilidades
{
    public static class ExtensionesCarWash
    {
        // Método de extensión 1: Búsqueda insensible a mayúsculas/minúsculas
        public static bool ContieneIgnorandoMayusculas(this string? textoOriginal, string? textoBuscado)
        {
            if (string.IsNullOrEmpty(textoOriginal) || string.IsNullOrEmpty(textoBuscado))
                return false;

            return textoOriginal.Contains(textoBuscado.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        // Método de extensión 2: Cálculo de porcentaje de descuento
        public static decimal AplicarDescuento(this decimal monto, decimal porcentaje)
        {
            if (porcentaje <= 0) return monto;
            if (porcentaje >= 100) return 0m;

            decimal descuento = monto * (porcentaje / 100m);
            return Math.Round(monto - descuento, 2);
        }
    }
}