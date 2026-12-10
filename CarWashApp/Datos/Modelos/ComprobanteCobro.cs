namespace CarWashApp.Datos.Modelos
{
    public record ComprobanteCobro(
        string CodigoTurno,
        string Placa,
        decimal Subtotal,
        decimal Descuento,
        decimal Total,
        DateTime FechaCobro
    );
}