using CarWashApp.Datos.Modelos;
using CarWashApp.Servicios;
using CarWashApp.Utilidades;

namespace CarWashApp
{
    public partial class CarWash : Form
    {
        private readonly GestorCarWash _gestor = new();
        private CancellationTokenSource? _ctsExportacion;

        public CarWash()
        {
            InitializeComponent();
            ConfigurarEventos();
        }

        private void ConfigurarEventos()
        {
            // REQUISITO UNIDAD 2: 2 suscriptores conectados al evento propio EstadoTurnoCambiado
            _gestor.EstadoTurnoCambiado += (sender, e) =>
            {
                lblUltimoAviso.Text = $"Último aviso: {e.Mensaje}";
            };

            _gestor.EstadoTurnoCambiado += (sender, e) =>
            {
                lstHistorialEventos.Items.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {e.Mensaje}");
            };
        }

        private async void CarWash_Load(object sender, EventArgs e)
        {
            try
            {
                cmbTipoVehiculo.DataSource = Enum.GetValues(typeof(TipoVehiculo));

                cmbFiltroEstado.Items.Add("Todos");
                foreach (var estado in Enum.GetValues(typeof(EstadoTurno)))
                    cmbFiltroEstado.Items.Add(estado);
                cmbFiltroEstado.SelectedIndex = 0;

                // Carga asíncrona desde SQL Server hacia los repositorios en memoria
                await _gestor.InicializarDesdeBDAsync();

                cmbLavador.DataSource = _gestor.Lavadores.ObtenerTodos();
                cmbLavador.DisplayMember = "Nombre";
                cmbLavador.ValueMember = "IdLavador";

                RefrescarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al conectar con la base de datos: {ex.Message}",
                    "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefrescarGrilla()
        {
            string filtroTexto = txtBuscarPlaca.Text;
            string? estadoSeleccionado = cmbFiltroEstado.SelectedItem?.ToString();

            // Usa el delegado Func<Turno, bool> + nuestro método de extensión ContieneIgnorandoMayusculas
            var listaFiltrada = _gestor.FiltrarTurnos(t =>
            {
                bool coincideTexto = string.IsNullOrWhiteSpace(filtroTexto) ||
                                     t.Servicio.Placa.ContieneIgnorandoMayusculas(filtroTexto) ||
                                     t.Cliente.ContieneIgnorandoMayusculas(filtroTexto);

                bool coincideEstado = estadoSeleccionado == "Todos" ||
                                      t.Estado.ToString() == estadoSeleccionado;

                return coincideTexto && coincideEstado;
            });

            dgvTurnos.DataSource = listaFiltrada.Select(t => new
            {
                Código = t.CodigoTurno,
                Placa = t.Servicio.Placa,
                Cliente = t.Cliente,
                Vehículo = t.Servicio.TipoVehiculo,
                Servicio = t.Servicio.NombreServicio,
                Lavador = _gestor.Lavadores.ObtenerPorClave(t.IdLavador.ToString())?.Nombre ?? "N/A",
                Estado = t.Estado,
                Total = t.Servicio.CalcularTotal().ToString("C2")
            }).ToList();
        }

        private async void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbLavador.SelectedValue is not int idLavador)
                    throw new ReglaCarWashException("Seleccione un lavador válido.");

                var tipo = (TipoVehiculo)cmbTipoVehiculo.SelectedItem!;

                await _gestor.RegistrarTurnoAsync(
                    txtCliente.Text,
                    txtPlaca.Text,
                    tipo,
                    chkLavadoCompleto.Checked,
                    idLavador
                );

                txtCliente.Clear();
                txtPlaca.Clear();
                chkLavadoCompleto.Checked = false;
                RefrescarGrilla();
            }
            catch (ReglaCarWashException ex)
            {
                MessageBox.Show(ex.Message, "Regla de Negocio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Dato Inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAvanzarEstado_Click(object sender, EventArgs e)
        {
            try
            {
                string codigo = ObtenerCodigoTurnoSeleccionado();
                await _gestor.AvanzarEstadoTurnoAsync(codigo);
                RefrescarGrilla();
            }
            catch (ReglaCarWashException ex)
            {
                MessageBox.Show(ex.Message, "Validación de Flujo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnCobrar_Click(object sender, EventArgs e)
        {
            try
            {
                string codigo = ObtenerCodigoTurnoSeleccionado();
                var comprobante = await _gestor.CobrarTurnoAsync(codigo);

                RefrescarGrilla();
                txtReporte.Text = GeneradorReportes.GenerarReporteTabla("Comprobantes Emitidos", _gestor.HistorialCobros);

                MessageBox.Show($"Cobro registrado exitosamente.\nTotal pagado: {comprobante.Total:C2}",
                    "Cobro Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ReglaCarWashException ex)
            {
                MessageBox.Show(ex.Message, "No se puede cobrar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ObtenerCodigoTurnoSeleccionado()
        {
            if (dgvTurnos.CurrentRow == null)
                throw new ReglaCarWashException("Seleccione un turno de la tabla primero.");

            return dgvTurnos.CurrentRow.Cells["Código"].Value?.ToString()
                ?? throw new ReglaCarWashException("No se pudo leer el código del turno.");
        }

        private void txtBuscarPlaca_TextChanged(object sender, EventArgs e) => RefrescarGrilla();

        private void cmbFiltroEstado_SelectedIndexChanged(object sender, EventArgs e) => RefrescarGrilla();

        private async void btnExportar_Click(object sender, EventArgs e)
        {
            _ctsExportacion = new CancellationTokenSource();
            btnExportar.Enabled = false;
            btnCancelarExport.Enabled = true;
            prgExportar.Value = 0;

            var progreso = new Progress<int>(valor => prgExportar.Value = valor);
            string ruta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "CierreCaja_CarWash.txt");

            try
            {
                string reporteGenerado = await _gestor.ExportarCierreCajaAsync(ruta, progreso, _ctsExportacion.Token);
                txtReporte.Text = reporteGenerado;
                MessageBox.Show($"Cierre de caja exportado en:\n{ruta}", "Exportación Lista", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (OperationCanceledException)
            {
                MessageBox.Show("La exportación del cierre de caja fue cancelada.", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                prgExportar.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al exportar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnExportar.Enabled = true;
                btnCancelarExport.Enabled = false;
                _ctsExportacion.Dispose();
                _ctsExportacion = null;
            }
        }

        private void btnCancelarExport_Click(object sender, EventArgs e)
        {
            _ctsExportacion?.Cancel();
        }
    }
}