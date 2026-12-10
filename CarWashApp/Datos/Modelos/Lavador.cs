using System.Collections;

namespace CarWashApp.Datos.Modelos
{
    public class Lavador : IEnumerable<Turno>
    {
        private readonly List<Turno> _turnosAsignados = new();

        public int IdLavador { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;

        public void AsignarTurno(Turno turno) => _turnosAsignados.Add(turno);
        public IReadOnlyList<Turno> Turnos => _turnosAsignados;

        public IEnumerator<Turno> GetEnumerator() => _turnosAsignados.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public override string ToString() => Nombre;
    }
}