using ProyectoRentaCarros.Datos;
using ProyectoRentaCarros.Entidades;

namespace ProyectoRentaCarros.Formularios
{
    public partial class FrmVehiculos : Form
    {
        private readonly VehiculoDAL _vehiculoDAL = new();
        private List<Vehiculo> _vehiculos = new();

        public FrmVehiculos()
        {
            InitializeComponent();
            if (!EstiloVisual.EnDisenador(this)) EstiloVisual.AsignarIconos(this);
        }

        private void FrmVehiculos_Load(object? sender, EventArgs e)
        {
            if (EstiloVisual.EnDisenador(this)) return;

            cmbEstado.SelectedIndex = 0;
            CargarVehiculos();
        }

        private void CargarVehiculos()
        {
            try
            {
                _vehiculos = _vehiculoDAL.Listar();
                FiltrarVehiculos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar vehículos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBuscar_TextChanged(object? sender, EventArgs e) => FiltrarVehiculos();

        private void FiltrarVehiculos()
        {
            string busqueda = txtBuscar.Text.Trim();
            dgvVehiculos.DataSource = _vehiculos.Where(v =>
                v.Placa.Contains(busqueda, StringComparison.CurrentCultureIgnoreCase)
                || v.Marca.Contains(busqueda, StringComparison.CurrentCultureIgnoreCase)
                || v.Modelo.Contains(busqueda, StringComparison.CurrentCultureIgnoreCase)).ToList();
            EstiloVisual.ConfigurarColumnas(dgvVehiculos);
            dgvVehiculos.ClearSelection();
        }

        private bool TryConstruirVehiculo(bool requiereId, out Vehiculo vehiculo)
        {
            vehiculo = new Vehiculo();

            if (requiereId && !int.TryParse(txtIdVehiculo.Text, out int id))
            {
                MessageBox.Show("Seleccione un vehículo de la tabla.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            else if (requiereId)
            {
                vehiculo.IdVehiculo = int.Parse(txtIdVehiculo.Text);
            }

            if (string.IsNullOrWhiteSpace(txtPlaca.Text) ||
                string.IsNullOrWhiteSpace(txtMarca.Text) ||
                string.IsNullOrWhiteSpace(txtModelo.Text) ||
                !int.TryParse(txtAnio.Text, out int anio) ||
                !decimal.TryParse(txtPrecioDia.Text, out decimal precioDia))
            {
                MessageBox.Show("Complete correctamente todos los campos numéricos y de texto.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            vehiculo.Placa = txtPlaca.Text.Trim();
            if (anio < 1900 || anio > DateTime.Today.Year + 1 || precioDia <= 0)
            {
                MessageBox.Show("Ingrese un año válido y un precio diario mayor que cero.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            vehiculo.Marca = txtMarca.Text.Trim();
            vehiculo.Modelo = txtModelo.Text.Trim();
            vehiculo.Anio = anio;
            vehiculo.PrecioDia = precioDia;
            vehiculo.Estado = cmbEstado.SelectedItem?.ToString() ?? "Disponible";
            return true;
        }

        private void LimpiarCampos()
        {
            txtIdVehiculo.Clear();
            txtPlaca.Clear();
            txtMarca.Clear();
            txtModelo.Clear();
            txtAnio.Clear();
            txtPrecioDia.Clear();
            cmbEstado.SelectedIndex = 0;
            txtPlaca.Focus();
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (!TryConstruirVehiculo(false, out Vehiculo vehiculo)) return;

            try
            {
                _vehiculoDAL.Insertar(vehiculo);
                MessageBox.Show("Vehículo registrado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarVehiculos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar vehículo: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            if (!TryConstruirVehiculo(true, out Vehiculo vehiculo)) return;

            try
            {
                _vehiculoDAL.Editar(vehiculo);
                MessageBox.Show("Vehículo actualizado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarVehiculos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar vehículo: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtIdVehiculo.Text, out int idVehiculo))
            {
                MessageBox.Show("Seleccione un vehículo para eliminar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Desea eliminar el vehículo seleccionado?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _vehiculoDAL.Eliminar(idVehiculo);
                MessageBox.Show("Vehículo eliminado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarVehiculos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar vehículo: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void dgvVehiculos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvVehiculos.Rows[e.RowIndex].DataBoundItem is Vehiculo v)
            {
                txtIdVehiculo.Text = v.IdVehiculo.ToString();
                txtPlaca.Text = v.Placa;
                txtMarca.Text = v.Marca;
                txtModelo.Text = v.Modelo;
                txtAnio.Text = v.Anio.ToString();
                txtPrecioDia.Text = v.PrecioDia.ToString("0.00");
                cmbEstado.SelectedItem = v.Estado;
            }
        }
    }
}
