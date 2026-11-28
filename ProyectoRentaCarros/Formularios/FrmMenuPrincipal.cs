namespace ProyectoRentaCarros.Formularios
{
    public partial class FrmMenuPrincipal : Form
    {
        public FrmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void AbrirFormularioHijo<T>() where T : Form, new()
        {
            Form? formularioExistente = MdiChildren.FirstOrDefault(f => f is T);
            if (formularioExistente != null)
            {
                formularioExistente.Activate();
                return;
            }

            T formulario = new()
            {
                MdiParent = this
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
