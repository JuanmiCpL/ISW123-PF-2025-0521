namespace CarWashApp.Datos.Modelos
{
    public class RepositorioMemoria<T> where T : class
    {
        private readonly Dictionary<string, T> _elementos = new();

        public void Guardar(string clave, T entidad) => _elementos[clave] = entidad;

        public T? ObtenerPorClave(string clave) =>
            _elementos.TryGetValue(clave, out var item) ? item : null;

        public List<T> ObtenerTodos() => _elementos.Values.ToList();

        public void Limpiar() => _elementos.Clear();
    }
}