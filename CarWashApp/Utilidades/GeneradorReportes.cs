using System.Globalization;
using System.Reflection;
using System.Text;

namespace CarWashApp.Utilidades
{
    public static class GeneradorReportes
    {
        private static readonly CultureInfo CulturaDominicana = new("es-DO");

        public static string GenerarReporteTabla<T>(string titulo, IEnumerable<T> datos)
        {
            var sb = new StringBuilder();
            var propiedades = typeof(T).GetProperties()
                .Select(p => new { Propiedad = p, Atributo = p.GetCustomAttribute<ColumnaAttribute>() })
                .Where(x => x.Atributo != null)
                .ToList();

            sb.AppendLine("======================================================================");
            sb.AppendLine($"  {titulo.ToUpper()}");
            sb.AppendLine($"  Generado: {DateTime.Now.ToString("dd/MM/yyyy hh:mm tt", CulturaDominicana)}");
            sb.AppendLine("======================================================================");

            if (propiedades.Count == 0)
            {
                sb.AppendLine("No hay propiedades marcadas con [Columna] para mostrar.");
                return sb.ToString();
            }

            // Encabezados dinámicos leídos por Reflection
            foreach (var item in propiedades)
            {
                sb.Append($"{item.Atributo!.Encabezado,-18}");
            }
            sb.AppendLine();
            sb.AppendLine(new string('-', propiedades.Count * 18));

            // Filas de datos formateadas en es-DO
            foreach (var fila in datos)
            {
                foreach (var item in propiedades)
                {
                    object? valor = item.Propiedad.GetValue(fila);
                    string textoFormateado = valor switch
                    {
                        decimal monto => monto.ToString("C2", CulturaDominicana), // Ej: RD$1,250.00
                        DateTime fecha => fecha.ToString("dd/MM/yyyy HH:mm", CulturaDominicana),
                        _ => valor?.ToString() ?? string.Empty
                    };

                    sb.Append($"{textoFormateado,-18}");
                }
                sb.AppendLine();
            }

            sb.AppendLine("======================================================================");
            return sb.ToString();
        }
    }
}