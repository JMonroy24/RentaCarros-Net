using ProyectoRentaCarros.Datos;
using ProyectoRentaCarros.Entidades;

namespace ProyectoRentaCarros.Formularios
{
    public partial class FrmClientes : Form
    {
        private readonly ClienteDAL _clienteDAL = new();
        private List<Cliente> _clientes = new();

        public FrmClientes()
        {
            InitializeComponent();
            if (!EstiloVisual.EnDisenador(this)) EstiloVisual.AsignarIconos(this);
        }

        private void FrmClientes_Load(object? sender, EventArgs e)
        {
            if (EstiloVisual.EnDisenador(this)) return;

            CargarClientes();
        }

        private void CargarClientes()
        {
            try
            {
                _clientes = _clienteDAL.Listar();
                FiltrarClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar clientes: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBuscar_TextChanged(object? sender, EventArgs e) => FiltrarClientes();

        private void FiltrarClientes()
        {
            string busqueda = txtBuscar.Text.Trim();
            dgvClientes.DataSource = _clientes.Where(c =>
                c.DUI.Contains(busqueda, StringComparison.CurrentCultureIgnoreCase)
                || c.NombreCompleto.Contains(busqueda, StringComparison.CurrentCultureIgnoreCase)).ToList();
            EstiloVisual.ConfigurarColumnas(dgvClientes);
            dgvClientes.ClearSelection();
        }

        private bool TryConstruirCliente(bool requiereId, out Cliente cliente)
        {
            cliente = new Cliente();

            if (requiereId && !int.TryParse(txtIdCliente.Text, out int id))
            {
                MessageBox.Show("Seleccione un cliente de la tabla.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            else if (requiereId)
            {
                cliente.IdCliente = int.Parse(txtIdCliente.Text);
            }

            if (!txtDUI.MaskCompleted ||
                string.IsNullOrWhiteSpace(txtNombres.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                string.IsNullOrWhiteSpace(txtLicencia.Text))
            {
                MessageBox.Show("Complete todos los campos del cliente (incluido el DUI completo).", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            cliente.DUI = txtDUI.Text.Trim();
            cliente.Nombres = txtNombres.Text.Trim();
            cliente.Apellidos = txtApellidos.Text.Trim();
            cliente.Telefono = txtTelefono.Text.Trim();
            cliente.Licencia = txtLicencia.Text.Trim();
            return true;
        }

        private void LimpiarCampos()
        {
            txtIdCliente.Clear();
            txtDUI.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            txtTelefono.Clear();
            txtLicencia.Clear();
            txtDUI.Focus();
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (!TryConstruirCliente(false, out Cliente cliente)) return;

            try
            {
                _clienteDAL.Insertar(cliente);
                MessageBox.Show("Cliente registrado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarClientes();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar cliente: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object? sender, EventArgs e)
        {
            if (!TryConstruirCliente(true, out Cliente cliente)) return;

            try
            {
                _clienteDAL.Editar(cliente);
                MessageBox.Show("Cliente actualizado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarClientes();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar cliente: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtIdCliente.Text, out int idCliente))
            {
                MessageBox.Show("Seleccione un cliente para eliminar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Desea eliminar el cliente seleccionado?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _clienteDAL.Eliminar(idCliente);
                MessageBox.Show("Cliente eliminado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarClientes();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar cliente: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void dgvClientes_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvClientes.Rows[e.RowIndex].DataBoundItem is Cliente c)
            {
                txtIdCliente.Text = c.IdCliente.ToString();
                txtDUI.Text = c.DUI;
                txtNombres.Text = c.Nombres;
                txtApellidos.Text = c.Apellidos;
                txtTelefono.Text = c.Telefono;
                txtLicencia.Text = c.Licencia;
            }
        }
    }
}
