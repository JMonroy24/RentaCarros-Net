using ProyectoRentaCarros.Entidades;

namespace ProyectoRentaCarros.Formularios
{
    public partial class FrmMenuPrincipal : Form
    {
        public FrmMenuPrincipal()
        {
            InitializeComponent();
            foreach (MdiClient area in Controls.OfType<MdiClient>())
                area.BackColor = Color.FromArgb(242, 245, 249);
            if (!EstiloVisual.EnDisenador(this)) EstiloVisual.AsignarIconos(this);
            ActualizarFecha();
        }

        public FrmMenuPrincipal(Usuario usuario) : this()
        {
            estadoUsuario.Text = $"Usuario: {usuario.NombreUsuario}";
            estadoRol.Text = $"Rol: {usuario.Rol}";
        }

        private void ActualizarFecha() => estadoFecha.Text = DateTime.Today.ToString("dd/MM/yyyy");

        private void relojEstado_Tick(object? sender, EventArgs e) => ActualizarFecha();

        private void AbrirFormularioHijo<T>() where T : Form, new()
        {
            Form? formularioExistente = MdiChildren.FirstOrDefault(f => f is T);
            if (formularioExistente != null)
            {
                if (formularioExistente.WindowState == FormWindowState.Minimized)
                    formularioExistente.WindowState = FormWindowState.Maximized;
                formularioExistente.Activate();
                return;
            }

            T formulario = new()
            {
                MdiParent = this,
                WindowState = FormWindowState.Maximized
            };
            formulario.Show();
        }

        private void btnMenuVehiculos_Click(object? sender, EventArgs e)
        {
            AbrirFormularioHijo<FrmVehiculos>();
        }

        private void btnMenuClientes_Click(object? sender, EventArgs e)
        {
            AbrirFormularioHijo<FrmClientes>();
        }

        private void btnMenuAlquileres_Click(object? sender, EventArgs e)
        {
            AbrirFormularioHijo<FrmAlquileres>();
        }

        private void btnSalir_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
