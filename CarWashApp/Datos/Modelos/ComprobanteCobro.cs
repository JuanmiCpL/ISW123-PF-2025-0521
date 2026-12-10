using CarWashApp.Utilidades;

namespace CarWashApp.Datos.Modelos
{
    public record ComprobanteCobro(
        [property: Columna("Turno")] string CodigoTurno,
        [property: Columna("Placa")] string Placa,
        [property: Columna("Subtotal")] decimal Subtotal,
        [property: Columna("Descuento")] decimal Descuento,
        [property: Columna("Total Cobrado")] decimal Total,
        [property: Columna("Fecha y Hora")] DateTime FechaCobro
    );
}