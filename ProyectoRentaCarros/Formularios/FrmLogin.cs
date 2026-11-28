using ProyectoRentaCarros.Datos;
using ProyectoRentaCarros.Entidades;

namespace ProyectoRentaCarros.Formularios
{
    public partial class FrmLogin : Form
    {
        private readonly UsuarioDAL _usuarioDAL = new();

        public FrmLogin()
        {
            InitializeComponent();
            if (!EstiloVisual.EnDisenador(this)) EstiloVisual.AsignarIconos(this);
        }

        private void btnIngresar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MessageBox.Show("Ingrese su usuario y contraseña.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Usuario? usuario = _usuarioDAL.ValidarLogin(txtUsuario.Text, txtClave.Text);
                if (usuario == null)
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Acceso denegado",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtClave.Clear();
                    txtClave.Focus();
                    return;
                }

                Hide();
                FrmMenuPrincipal menu = new(usuario);
                menu.FormClosed += (_, _) => Close();
                menu.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al iniciar sesión: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSalir_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
