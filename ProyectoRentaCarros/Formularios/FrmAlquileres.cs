using ProyectoRentaCarros.Datos;
using ProyectoRentaCarros.Entidades;

namespace ProyectoRentaCarros.Formularios
{
    public partial class FrmAlquileres : Form
    {
        private readonly ClienteDAL _clienteDAL = new();
        private readonly VehiculoDAL _vehiculoDAL = new();
        private readonly AlquilerDAL _alquilerDAL = new();
        private bool _refrescando;
        private bool _operacionEnCurso;

        public FrmAlquileres()
        {
            InitializeComponent();
            if (!EstiloVisual.EnDisenador(this)) EstiloVisual.AsignarIconos(this);
        }

        private void FrmAlquileres_Load(object? sender, EventArgs e)
        {
            if (EstiloVisual.EnDisenador(this)) return;
            dtpFechaInicio.Value = DateTime.Today;
            dtpFechaFin.Value = DateTime.Today.AddDays(1);
        }

        private void FrmAlquileres_Activated(object? sender, EventArgs e)
        {
            if (!_operacionEnCurso) RefrescarDatos();
        }

        public void RefrescarDatos()
        {
            if (_refrescando || EstiloVisual.EnDisenador(this) || !IsHandleCreated) return;
            _refrescando = true;
            try
            {
                int? clienteId = (cmbCliente.SelectedItem as Cliente)?.IdCliente;
                int? vehiculoId = (cmbVehiculo.SelectedItem as Vehiculo)?.IdVehiculo;
                int? alquilerId = (dgvAlquileres.CurrentRow?.DataBoundItem as Alquiler)?.IdAlquiler;
                // Consultar antes de cambiar los controles mantiene los datos anteriores si falla la conexión.
                var clientes = _clienteDAL.Listar();
                var disponibles = _vehiculoDAL.ListarDisponibles();
                var historial = _alquilerDAL.Listar();

                cmbCliente.DisplayMember = nameof(Cliente.NombreCompleto);
                cmbCliente.ValueMember = nameof(Cliente.IdCliente);
                cmbCliente.DataSource = clientes;
                if (clienteId.HasValue && clientes.Any(c => c.IdCliente == clienteId)) cmbCliente.SelectedValue = clienteId.Value;

                cmbVehiculo.DisplayMember = nameof(Vehiculo.DescripcionCompleta);
                cmbVehiculo.ValueMember = nameof(Vehiculo.IdVehiculo);
                cmbVehiculo.DataSource = disponibles;
                if (vehiculoId.HasValue && disponibles.Any(v => v.IdVehiculo == vehiculoId)) cmbVehiculo.SelectedValue = vehiculoId.Value;
                ActualizarPrecio();

                dgvAlquileres.DataSource = historial;
                EstiloVisual.ConfigurarColumnas(dgvAlquileres);
                dgvAlquileres.ClearSelection();
                dgvAlquileres.CurrentCell = null;
                if (alquilerId.HasValue)
                {
                    foreach (DataGridViewRow fila in dgvAlquileres.Rows)
                    {
                        if (fila.DataBoundItem is Alquiler alquiler && alquiler.IdAlquiler == alquilerId)
                        {
                            dgvAlquileres.CurrentCell = fila.Cells[nameof(Alquiler.IdAlquiler)];
                            fila.Selected = true;
                            break;
                        }
                    }
                }
                ActualizarSeleccion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al refrescar alquileres: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { _refrescando = false; }
        }

        private void ActualizarPrecio()
        {
            txtPrecioDia.Text = (cmbVehiculo.SelectedItem as Vehiculo)?.PrecioDia.ToString("0.00") ?? string.Empty;
            txtTotalPagar.Clear();
        }

        private void cmbVehiculo_SelectedIndexChanged(object? sender, EventArgs e) => ActualizarPrecio();

        private void fechas_ValueChanged(object? sender, EventArgs e) => txtTotalPagar.Clear();

        private void dgvAlquileres_SelectionChanged(object? sender, EventArgs e) => ActualizarSeleccion();

        private void ActualizarSeleccion()
        {
            var alquiler = dgvAlquileres.SelectedRows.Count > 0
                ? dgvAlquileres.SelectedRows[0].DataBoundItem as Alquiler : null;
            txtIdAlquiler.Text = alquiler?.IdAlquiler.ToString() ?? string.Empty;
            btnDevolver.Enabled = alquiler != null;
        }

        private bool TryCalcularTotal(out decimal totalPagar)
        {
            totalPagar = 0;
            if (cmbVehiculo.SelectedItem is not Vehiculo vehiculo)
            {
                MessageBox.Show("Seleccione un vehículo disponible.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            try
            {
                totalPagar = Alquiler.CalcularTotal(dtpFechaInicio.Value, dtpFechaFin.Value, vehiculo.PrecioDia);
                txtTotalPagar.Text = totalPagar.ToString("0.00");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        private void btnCalcular_Click(object? sender, EventArgs e) => TryCalcularTotal(out _);

        private void btnRegistrar_Click(object? sender, EventArgs e)
        {
            if (_operacionEnCurso) return;
            if (cmbCliente.SelectedItem is not Cliente cliente || cmbVehiculo.SelectedItem is not Vehiculo vehiculo)
            {
                MessageBox.Show("Seleccione un cliente y un vehículo disponible.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!TryCalcularTotal(out decimal totalPagar)) return;
            _operacionEnCurso = true;
            try
            {
                _alquilerDAL.Insertar(new Alquiler(cliente.IdCliente, vehiculo.IdVehiculo,
                    dtpFechaInicio.Value.Date, dtpFechaFin.Value.Date, totalPagar));
                RefrescarDatos();
                LimpiarCampos();
                MessageBox.Show("Alquiler registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar alquiler: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { _operacionEnCurso = false; }
        }

        private void btnDevolver_Click(object? sender, EventArgs e)
        {
            if (_operacionEnCurso || dgvAlquileres.SelectedRows.Count == 0
                || dgvAlquileres.SelectedRows[0].DataBoundItem is not Alquiler seleccionado) return;
            _operacionEnCurso = true;
            try
            {
                // No devolver un registro antiguo si el mismo vehículo ya se alquiló otra vez.
                var ultimo = _alquilerDAL.Listar().Where(a => a.IdVehiculo == seleccionado.IdVehiculo)
                    .OrderByDescending(a => a.IdAlquiler).FirstOrDefault();
                var vehiculo = _vehiculoDAL.ObtenerPorId(seleccionado.IdVehiculo);
                if (ultimo?.IdAlquiler != seleccionado.IdAlquiler || vehiculo?.Estado != "Rentado")
                {
                    RefrescarDatos();
                    MessageBox.Show("Seleccione el último alquiler de un vehículo que siga rentado.", "Devolución",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (MessageBox.Show($"¿Devolver el vehículo {vehiculo.Placa} del alquiler {seleccionado.IdAlquiler}?",
                    "Confirmar devolución", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                if (!_alquilerDAL.DevolverVehiculo(seleccionado.IdVehiculo))
                    throw new InvalidOperationException("No se pudo actualizar el vehículo seleccionado.");
                RefrescarDatos();
                LimpiarCampos();
                MessageBox.Show("Vehículo devuelto. Ya está disponible para un nuevo alquiler.", "Devolución",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al devolver vehículo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { _operacionEnCurso = false; }
        }

        private void LimpiarCampos()
        {
            dgvAlquileres.ClearSelection();
            dgvAlquileres.CurrentCell = null;
            ActualizarSeleccion();
            dtpFechaInicio.Value = DateTime.Today;
            dtpFechaFin.Value = DateTime.Today.AddDays(1);
            ActualizarPrecio();
        }

        private void btnLimpiar_Click(object? sender, EventArgs e) => LimpiarCampos();
    }
}
