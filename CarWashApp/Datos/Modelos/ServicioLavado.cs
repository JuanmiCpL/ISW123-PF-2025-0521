namespace CarWashApp.Datos.Modelos
{
    public abstract class ServicioLavado : ICobrable, IComparable<ServicioLavado>
    {
        private string _placa = string.Empty;
        private decimal _precioBase;

        public string Placa
        {
            get => _placa;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La placa del vehículo es obligatoria.");
                _placa = value.Trim().ToUpper();
            }
        }

        public TipoVehiculo TipoVehiculo { get; set; }

        public decimal PrecioBase
        {
            get => _precioBase;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(PrecioBase), "El precio base debe ser mayor a cero.");
                _precioBase = value;
            }
        }

        public abstract string NombreServicio { get; }
        public abstract decimal CalcularTotal();

        // Permite ordenar servicios de menor a mayor precio
        public int CompareTo(ServicioLavado? otro)
        {
            if (otro is null) return 1;
            return CalcularTotal().CompareTo(otro.CalcularTotal());
        }
    }

    public class LavadoSencillo : ServicioLavado
    {
        public override string NombreServicio => "LavadoSencillo";
        public override decimal CalcularTotal() => PrecioBase;
    }

    public class LavadoCompleto : ServicioLavado
    {
        public decimal RecargoCera { get; set; } = 300m;
        public override string NombreServicio => "LavadoCompleto";
        public override decimal CalcularTotal() => PrecioBase + RecargoCera;
    }
}