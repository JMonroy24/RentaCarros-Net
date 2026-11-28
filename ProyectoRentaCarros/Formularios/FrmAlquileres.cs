using ProyectoRentaCarros.Datos;
using ProyectoRentaCarros.Entidades;

namespace ProyectoRentaCarros.Formularios
{
    public partial class FrmAlquileres : Form
    {
        private readonly ClienteDAL _clienteDAL = new();
        private readonly VehiculoDAL _vehiculoDAL = new();
        private readonly AlquilerDAL _alquilerDAL = new();

        public FrmAlquileres()
        {
            InitializeComponent();
        }

        private void FrmAlquileres_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;

            dtpFechaInicio.Value = DateTime.Today;
            dtpFechaFin.Value = DateTime.Today.AddDays(1);
            CargarCombos();
            CargarAlquileres();
        }

        private void CargarCombos()
        {
            try
            {
                cmbCliente.DataSource = null;
                cmbCliente.DisplayMember = "Nombres";
                cmbCliente.ValueMember = "IdCliente";
                cmbCliente.DataSource = _clienteDAL.Listar();

                cmbVehiculo.DataSource = null;
                cmbVehiculo.DisplayMember = "DescripcionCompleta";
                cmbVehiculo.ValueMember = "IdVehiculo";
                cmbVehiculo.DataSource = _vehiculoDAL.ListarDisponibles();

                if (cmbVehiculo.Items.Count == 0)
                {
                    txtPrecioDia.Clear();
                    txtTotalPagar.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar listas: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarAlquileres()
        {
            try
            {
                dgvAlquileres.DataSource = null;
                dgvAlquileres.DataSource = _alquilerDAL.Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar alquileres: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbVehiculo_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbVehiculo.SelectedItem is Vehiculo vehiculo)
            {
                txtPrecioDia.Text = vehiculo.PrecioDia.ToString("0.00");
                txtTotalPagar.Clear();
            }
        }

        private bool TryCalcularTotal(out decimal totalPagar)
        {
            totalPagar = 0;

            if (!decimal.TryParse(txtPrecioDia.Text, out decimal precioDia) || precioDia <= 0)
            {
                MessageBox.Show("Seleccione un vehículo disponible.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                totalPagar = Alquiler.CalcularTotal(dtpFechaInicio.Value, dtpFechaFin.Value, precioDia);
                txtTotalPagar.Text = totalPagar.ToString("0.00");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        private void btnCalcular_Click(object? sender, EventArgs e)
        {
            TryCalcularTotal(out _);
        }

        private void btnRegistrar_Click(object? sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue == null || cmbVehiculo.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cliente y un vehículo disponible.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryCalcularTotal(out decimal totalPagar)) return;

            try
            {
                Alquiler alquiler = new(
                    idCliente: Convert.ToInt32(cmbCliente.SelectedValue),
                    idVehiculo: Convert.ToInt32(cmbVehiculo.SelectedValue),
                    fechaInicio: dtpFechaInicio.Value.Date,
                    fechaFin: dtpFechaFin.Value.Date,
                    totalPagar: totalPagar
                );

                _alquilerDAL.Insertar(alquiler);
                MessageBox.Show("Alquiler registrado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarCombos();
                CargarAlquileres();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar alquiler: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            txtIdAlquiler.Clear();
            txtTotalPagar.Clear();
            dtpFechaInicio.Value = DateTime.Today;
            dtpFechaFin.Value = DateTime.Today.AddDays(1);
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
}
