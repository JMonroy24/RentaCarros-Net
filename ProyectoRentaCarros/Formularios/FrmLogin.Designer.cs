namespace ProyectoRentaCarros.Formularios
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelEncabezado = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            grupoAcceso = new GroupBox();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblClave = new Label();
            txtClave = new TextBox();
            btnIngresar = new Button();
            btnSalir = new Button();
            lblAyuda = new Label();
            panelEncabezado.SuspendLayout();
            grupoAcceso.SuspendLayout();
            SuspendLayout();
            // panelEncabezado
            panelEncabezado.Name = "panelEncabezado";
            panelEncabezado.Dock = DockStyle.Top;
            panelEncabezado.Height = 110;
            panelEncabezado.BackColor = Color.FromArgb(24, 43, 65);
            // lblTitulo
            lblTitulo.Name = "lblTitulo";
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(24, 18);
            lblTitulo.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Text = "Renta de Carros";
            // lblSubtitulo
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Location = new Point(26, 62);
            lblSubtitulo.Font = new Font("Segoe UI", 9.5F);
            lblSubtitulo.ForeColor = Color.FromArgb(200, 217, 237);
            lblSubtitulo.Text = "Tu flota, tus clientes y tus alquileres en un solo lugar.";
            // grupoAcceso
            grupoAcceso.Name = "grupoAcceso";
            grupoAcceso.Location = new Point(32, 134);
            grupoAcceso.Size = new Size(436, 250);
            grupoAcceso.Text = "Acceso al sistema";
            grupoAcceso.BackColor = Color.White;
            grupoAcceso.Font = new Font("Segoe UI", 10F);
            // lblUsuario
            lblUsuario.Name = "lblUsuario";
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(24, 30);
            lblUsuario.Text = "Usuario";
            // txtUsuario
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Location = new Point(24, 56);
            txtUsuario.Size = new Size(388, 25);
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            txtUsuario.MaxLength = 50;
            txtUsuario.TabIndex = 0;
            // lblClave
            lblClave.Name = "lblClave";
            lblClave.AutoSize = true;
            lblClave.Location = new Point(24, 100);
            lblClave.Text = "Contraseña";
            // txtClave
            txtClave.Name = "txtClave";
            txtClave.Location = new Point(24, 126);
            txtClave.Size = new Size(388, 25);
            txtClave.BorderStyle = BorderStyle.FixedSingle;
            txtClave.MaxLength = 100;
            txtClave.TabIndex = 1;
            txtClave.UseSystemPasswordChar = true;
            // btnIngresar
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Location = new Point(24, 182);
            btnIngresar.Size = new Size(188, 38);
            btnIngresar.Text = "Ingresar";
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.BackColor = Color.FromArgb(37, 99, 180);
            btnIngresar.ForeColor = Color.White;
            btnIngresar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnIngresar.Padding = new Padding(8, 0, 6, 0);
            btnIngresar.Cursor = Cursors.Hand;
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            // btnSalir
            btnSalir.Name = "btnSalir";
            btnSalir.Location = new Point(224, 182);
            btnSalir.Size = new Size(188, 38);
            btnSalir.Text = "Salir";
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.BackColor = Color.FromArgb(95, 108, 125);
            btnSalir.ForeColor = Color.White;
            btnSalir.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSalir.Padding = new Padding(8, 0, 6, 0);
            btnSalir.Cursor = Cursors.Hand;
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            btnIngresar.TabIndex = 2;
            btnSalir.TabIndex = 3;
            // lblAyuda
            lblAyuda.Name = "lblAyuda";
            lblAyuda.AutoSize = true;
            lblAyuda.Location = new Point(34, 405);
            lblAyuda.ForeColor = Color.FromArgb(95, 108, 125);
            lblAyuda.Font = new Font("Segoe UI", 9F);
            lblAyuda.Text = "GESTIÓN DE FLOTA  ·  CLIENTES  ·  ALQUILERES";
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(242, 245, 249);
            ForeColor = Color.FromArgb(35, 52, 72);
            ClientSize = new Size(500, 450);
            Name = "FrmLogin";
            Text = "Inicio de sesión | Renta de Carros";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            AcceptButton = btnIngresar;
            CancelButton = btnSalir;
            panelEncabezado.Controls.Add(lblTitulo);
            panelEncabezado.Controls.Add(lblSubtitulo);
            grupoAcceso.Controls.Add(lblUsuario);
            grupoAcceso.Controls.Add(txtUsuario);
            grupoAcceso.Controls.Add(lblClave);
            grupoAcceso.Controls.Add(txtClave);
            grupoAcceso.Controls.Add(btnIngresar);
            grupoAcceso.Controls.Add(btnSalir);
            Controls.Add(grupoAcceso);
            Controls.Add(lblAyuda);
            Controls.Add(panelEncabezado);
            grupoAcceso.ResumeLayout(false);
            grupoAcceso.PerformLayout();
            panelEncabezado.ResumeLayout(false);
            panelEncabezado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelEncabezado;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private GroupBox grupoAcceso;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblClave;
        private TextBox txtClave;
        private Button btnIngresar;
        private Button btnSalir;
        private Label lblAyuda;
    }
}
