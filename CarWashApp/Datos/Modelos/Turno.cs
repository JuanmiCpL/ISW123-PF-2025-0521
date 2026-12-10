namespace CarWashApp.Datos.Modelos
{
    public class Turno
    {
        public string CodigoTurno { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public ServicioLavado Servicio { get; set; } = null!;
        public int IdLavador { get; set; }
        public EstadoTurno Estado { get; set; } = EstadoTurno.Pendiente;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}