using CarWashApp.Datos.Dal;
using CarWashApp.Datos.Modelos;
using CarWashApp.Utilidades;

namespace CarWashApp.Servicios
{
    // Argumentos personalizados para el evento propio
    public class TurnoEventArgs : EventArgs
    {
        public Turno Turno { get; }
        public string Mensaje { get; }

        public TurnoEventArgs(Turno turno, string mensaje)
        {
            Turno = turno;
            Mensaje = mensaje;
        }
    }

    public class GestorCarWash
    {
        private readonly LavadorDAL _lavadorDal = new();
        private readonly TurnoDAL _turnoDal = new();
        private readonly CobroDAL _cobroDal = new();

        // Repositorios genéricos en memoria (List y Dictionary internos)
        public RepositorioMemoria<Lavador> Lavadores { get; } = new();
        public RepositorioMemoria<Turno> Turnos { get; } = new();
        public List<ComprobanteCobro> HistorialCobros { get; } = new();

        // REQUISITO UNIDAD 2: Evento propio con EventHandler<T> (le conetaremos 2 suscriptores en Form1)
        public event EventHandler<TurnoEventArgs>? EstadoTurnoCambiado;

        // REQUISITO UNIDAD 2: Asincronía al cargar desde SQL Server sin congelar la ventana
        public async Task InicializarDesdeBDAsync()
        {
            Lavadores.Limpiar();
            Turnos.Limpiar();

            var listaLavadores = await _lavadorDal.ObtenerActivosAsync();
            foreach (var lavador in listaLavadores)
            {
                Lavadores.Guardar(lavador.IdLavador.ToString(), lavador);
            }

            var listaTurnos = await _turnoDal.ObtenerTodosAsync();
            foreach (var turno in listaTurnos)
            {
                Turnos.Guardar(turno.CodigoTurno, turno);
                var lavador = Lavadores.ObtenerPorClave(turno.IdLavador.ToString());
                lavador?.AsignarTurno(turno);
            }
        }

        // REQUISITO UNIDAD 2: Expresión switch con patrones (Pattern Matching) para calcular tarifa base
        public decimal CalcularTarifaBase(TipoVehiculo tipo, bool esLavadoCompleto) => (tipo, esLavadoCompleto) switch
        {
            (TipoVehiculo.Sedan, false) => 350m,
            (TipoVehiculo.Sedan, true) => 500m,
            (TipoVehiculo.Jeepeta, false) => 500m,
            (TipoVehiculo.Jeepeta, true) => 700m,
            (TipoVehiculo.Camioneta, false) => 700m,
            (TipoVehiculo.Camioneta, true) => 950m,
            _ => throw new ReglaCarWashException("Combinación de vehículo y servicio no válida.")
        };

        // REGLA 1 Y 2: Validaciones de negocio + guardado en SQL y Memoria
        public async Task RegistrarTurnoAsync(string cliente, string placa, TipoVehiculo tipo, bool esCompleto, int idLavador)
        {
            if (string.IsNullOrWhiteSpace(cliente))
                throw new ReglaCarWashException("Debe indicar el nombre del cliente.");

            var lavador = Lavadores.ObtenerPorClave(idLavador.ToString())
                ?? throw new ReglaCarWashException("El lavador seleccionado no existe o está inactivo.");

            // Regla: Un lavador no puede tener más de 2 vehículos activos (Pendiente o EnProceso) a la vez
            int cargaActiva = lavador.Count(t => t.Estado is EstadoTurno.Pendiente or EstadoTurno.EnProceso);
            if (cargaActiva >= 2)
                throw new ReglaCarWashException($"El lavador {lavador.Nombre} ya tiene el máximo de 2 vehículos asignados.");

            // Regla: No duplicar una placa que ya esté en proceso dentro del Car Wash
            bool placaActiva = Turnos.ObtenerTodos().Any(t =>
                t.Servicio.Placa.Equals(placa.Trim(), StringComparison.OrdinalIgnoreCase) &&
                t.Estado != EstadoTurno.Cobrado);

            if (placaActiva)
                throw new ReglaCarWashException($"La placa {placa.ToUpper()} ya tiene un turno activo sin cobrar.");

            decimal precioBase = CalcularTarifaBase(tipo, esCompleto);
            ServicioLavado servicio = esCompleto
                ? new LavadoCompleto { Placa = placa, TipoVehiculo = tipo, PrecioBase = precioBase }
                : new LavadoSencillo { Placa = placa, TipoVehiculo = tipo, PrecioBase = precioBase };

            string codigo = $"TUR-{Turnos.ObtenerTodos().Count + 1:D3}";
            var nuevoTurno = new Turno
            {
                CodigoTurno = codigo,
                Cliente = cliente.Trim(),
                Servicio = servicio,
                IdLavador = idLavador,
                Estado = EstadoTurno.Pendiente,
                FechaRegistro = DateTime.Now
            };

            await _turnoDal.InsertarAsync(nuevoTurno);
            Turnos.Guardar(nuevoTurno.CodigoTurno, nuevoTurno);
            lavador.AsignarTurno(nuevoTurno);

            EstadoTurnoCambiado?.Invoke(this, new TurnoEventArgs(nuevoTurno, $"Nuevo turno {codigo} registrado para placa {servicio.Placa}."));
        }

        // REGLA 3: Flujo estricto de estados (Pendiente -> EnProceso -> Completado)
        public async Task AvanzarEstadoTurnoAsync(string codigoTurno)
        {
            var turno = Turnos.ObtenerPorClave(codigoTurno)
                ?? throw new ReglaCarWashException("No se encontró el turno seleccionado.");

            EstadoTurno siguienteEstado = turno.Estado switch
            {
                EstadoTurno.Pendiente => EstadoTurno.EnProceso,
                EstadoTurno.EnProceso => EstadoTurno.Completado,
                EstadoTurno.Completado => throw new ReglaCarWashException("El lavado ya está completado. Proceda a cobrarlo."),
                EstadoTurno.Cobrado => throw new ReglaCarWashException("Este turno ya fue cobrado y cerrado."),
                _ => throw new ReglaCarWashException("Estado de turno desconocido.")
            };

            await _turnoDal.ActualizarEstadoAsync(codigoTurno, siguienteEstado);
            turno.Estado = siguienteEstado;

            EstadoTurnoCambiado?.Invoke(this, new TurnoEventArgs(turno, $"Turno {codigoTurno} ({turno.Servicio.Placa}) pasó a: {siguienteEstado}."));
        }

        // REGLA 4 Y 5: Solo se cobra si está Completado + 10% descuento si supera RD$1,000
        public async Task<ComprobanteCobro> CobrarTurnoAsync(string codigoTurno)
        {
            var turno = Turnos.ObtenerPorClave(codigoTurno)
                ?? throw new ReglaCarWashException("No se encontró el turno a cobrar.");

            if (turno.Estado != EstadoTurno.Completado)
                throw new ReglaCarWashException($"No se puede cobrar el turno {codigoTurno} en estado '{turno.Estado}'. Debe completarse primero.");

            decimal subtotal = turno.Servicio.CalcularTotal();
            decimal porcentajeDescuento = subtotal >= 1000m ? 10m : 0m;
            decimal totalFinal = subtotal.AplicarDescuento(porcentajeDescuento); // Usa nuestro método de extensión
            decimal montoDescuento = subtotal - totalFinal;

            var comprobante = new ComprobanteCobro(
                turno.CodigoTurno,
                turno.Servicio.Placa,
                subtotal,
                montoDescuento,
                totalFinal,
                DateTime.Now
            );

            await _cobroDal.RegistrarCobroAsync(comprobante);
            turno.Estado = EstadoTurno.Cobrado;
            HistorialCobros.Add(comprobante);

            EstadoTurnoCambiado?.Invoke(this, new TurnoEventArgs(turno, $"Cobro realizado: {codigoTurno} por {totalFinal:C2}."));
            return comprobante;
        }

        // REQUISITO UNIDAD 2: Filtro usando delegado Func<Turno, bool> y lambdas
        public List<Turno> FiltrarTurnos(Func<Turno, bool> criterio)
        {
            return Turnos.ObtenerTodos().Where(criterio).ToList();
        }

        // REQUISITO UNIDAD 2: Operación asíncrona con IProgress<int> y CancellationToken
        public async Task<string> ExportarCierreCajaAsync(string rutaArchivo, IProgress<int> progreso, CancellationToken token)
        {
            string reporte = GeneradorReportes.GenerarReporteTabla("Cierre de Caja - Car Wash", HistorialCobros);

            for (int i = 1; i <= 5; i++)
            {
                token.ThrowIfCancellationRequested();
                await Task.Delay(300, token); // Simula procesamiento sin congelar la ventana
                progreso.Report(i * 20);
            }

            await File.WriteAllTextAsync(rutaArchivo, reporte, token);
            return reporte;
        }
    }
}