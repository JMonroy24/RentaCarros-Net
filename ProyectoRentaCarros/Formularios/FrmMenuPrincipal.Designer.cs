namespace ProyectoRentaCarros.Formularios
{
    partial class FrmMenuPrincipal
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
            lblEncabezado = new Label();
            lblSubtitulo = new Label();
            menuPrincipal = new MenuStrip();
            barraHerramientas = new ToolStrip();
            btnMenuVehiculos = new ToolStripMenuItem();
            toolVehiculos = new ToolStripButton();
            btnMenuClientes = new ToolStripMenuItem();
            toolClientes = new ToolStripButton();
            btnMenuAlquileres = new ToolStripMenuItem();
            toolAlquileres = new ToolStripButton();
            btnSalir = new ToolStripMenuItem();
            toolSalir = new ToolStripButton();
            barraEstado = new StatusStrip();
            estadoUsuario = new ToolStripStatusLabel();
            estadoRol = new ToolStripStatusLabel();
            estadoFecha = new ToolStripStatusLabel();
            relojEstado = new System.Windows.Forms.Timer(components);
            panelEncabezado.SuspendLayout();
            menuPrincipal.SuspendLayout();
            barraHerramientas.SuspendLayout();
            barraEstado.SuspendLayout();
            SuspendLayout();
            // panelEncabezado
            panelEncabezado.Name = "panelEncabezado";
            panelEncabezado.Dock = DockStyle.Top;
            panelEncabezado.Height = 80;
            panelEncabezado.BackColor = Color.FromArgb(24, 43, 65);
            // lblEncabezado
            lblEncabezado.Name = "lblEncabezado";
            lblEncabezado.AutoSize = true;
            lblEncabezado.Location = new Point(24, 18);
            lblEncabezado.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblEncabezado.ForeColor = Color.White;
            lblEncabezado.Text = "Renta de Carros";
            // lblSubtitulo
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Location = new Point(26, 51);
            lblSubtitulo.Font = new Font("Segoe UI", 9.5F);
            lblSubtitulo.ForeColor = Color.FromArgb(200, 217, 237);
            lblSubtitulo.Text = "Centro de gestión · acceso rápido a tu operación diaria";
            // menuPrincipal
            menuPrincipal.Name = "menuPrincipal";
            menuPrincipal.Dock = DockStyle.Top;
            menuPrincipal.BackColor = Color.White;
            menuPrincipal.ForeColor = Color.FromArgb(35, 52, 72);
            menuPrincipal.Font = new Font("Segoe UI", 10F);
            // barraHerramientas
            barraHerramientas.Name = "barraHerramientas";
            barraHerramientas.Dock = DockStyle.Top;
            barraHerramientas.AutoSize = false;
            barraHerramientas.Height = 48;
            barraHerramientas.BackColor = Color.FromArgb(231, 237, 245);
            barraHerramientas.GripStyle = ToolStripGripStyle.Hidden;
            barraHerramientas.Padding = new Padding(16, 4, 16, 4);
            barraHerramientas.ImageScalingSize = new Size(20, 20);
            barraHerramientas.Font = new Font("Segoe UI", 10F);
            // btnMenuVehiculos
            btnMenuVehiculos.Name = "btnMenuVehiculos";
            btnMenuVehiculos.Text = "Vehículos";
            btnMenuVehiculos.Click += btnMenuVehiculos_Click;
            // toolVehiculos
            toolVehiculos.Name = "toolVehiculos";
            toolVehiculos.Text = "Vehículos";
            toolVehiculos.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            toolVehiculos.Padding = new Padding(12, 4, 12, 4);
            toolVehiculos.ImageTransparentColor = Color.Transparent;
            toolVehiculos.Click += btnMenuVehiculos_Click;
            // btnMenuClientes
            btnMenuClientes.Name = "btnMenuClientes";
            btnMenuClientes.Text = "Clientes";
            btnMenuClientes.Click += btnMenuClientes_Click;
            // toolClientes
            toolClientes.Name = "toolClientes";
            toolClientes.Text = "Clientes";
            toolClientes.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            toolClientes.Padding = new Padding(12, 4, 12, 4);
            toolClientes.ImageTransparentColor = Color.Transparent;
            toolClientes.Click += btnMenuClientes_Click;
            // btnMenuAlquileres
            btnMenuAlquileres.Name = "btnMenuAlquileres";
            btnMenuAlquileres.Text = "Alquileres";
            btnMenuAlquileres.Click += btnMenuAlquileres_Click;
            // toolAlquileres
            toolAlquileres.Name = "toolAlquileres";
            toolAlquileres.Text = "Alquileres";
            toolAlquileres.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            toolAlquileres.Padding = new Padding(12, 4, 12, 4);
            toolAlquileres.ImageTransparentColor = Color.Transparent;
            toolAlquileres.Click += btnMenuAlquileres_Click;
            // btnSalir
            btnSalir.Name = "btnSalir";
            btnSalir.Text = "Salir";
            btnSalir.Click += btnSalir_Click;
            // toolSalir
            toolSalir.Name = "toolSalir";
            toolSalir.Text = "Salir";
            toolSalir.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            toolSalir.Padding = new Padding(12, 4, 12, 4);
            toolSalir.ImageTransparentColor = Color.Transparent;
            toolSalir.Click += btnSalir_Click;
            menuPrincipal.Items.AddRange(new ToolStripItem[] { btnMenuVehiculos, btnMenuClientes, btnMenuAlquileres, btnSalir });
            barraHerramientas.Items.AddRange(new ToolStripItem[] { toolVehiculos, toolClientes, toolAlquileres, toolSalir });
            // barraEstado
            barraEstado.Name = "barraEstado";
            barraEstado.Dock = DockStyle.Bottom;
            barraEstado.BackColor = Color.FromArgb(24, 43, 65);
            barraEstado.ForeColor = Color.White;
            barraEstado.Font = new Font("Segoe UI", 9.5F);
            barraEstado.SizingGrip = false;
            barraEstado.Padding = new Padding(16, 4, 16, 4);
            // estadoUsuario
            estadoUsuario.Name = "estadoUsuario";
            estadoUsuario.Text = "Usuario: sin sesión";
            estadoUsuario.Margin = new Padding(0, 0, 24, 0);
            // estadoRol
            estadoRol.Name = "estadoRol";
            estadoRol.Text = "Rol: sin sesión";
            estadoRol.Margin = new Padding(0, 0, 24, 0);
            // estadoFecha
            estadoFecha.Name = "estadoFecha";
            estadoFecha.Text = "Fecha";
            estadoFecha.Margin = new Padding(0, 0, 24, 0);
            estadoFecha.Spring = true;
            estadoFecha.TextAlign = ContentAlignment.MiddleRight;
            barraEstado.Items.AddRange(new ToolStripItem[] { estadoUsuario, estadoRol, estadoFecha });
            // relojEstado
            relojEstado.Interval = 60000;
            relojEstado.Enabled = true;
            relojEstado.Tick += relojEstado_Tick;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(242, 245, 249);
            ForeColor = Color.FromArgb(35, 52, 72);
            ClientSize = new Size(1280, 880);
            Name = "FrmMenuPrincipal";
            Text = "Renta de Carros | Gestión de flota";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1120, 800);
            IsMdiContainer = true;
            MainMenuStrip = menuPrincipal;
            WindowState = FormWindowState.Maximized;
            panelEncabezado.Controls.Add(lblEncabezado);
            panelEncabezado.Controls.Add(lblSubtitulo);
            Controls.Add(barraHerramientas);
            Controls.Add(menuPrincipal);
            Controls.Add(panelEncabezado);
            Controls.Add(barraEstado);
            barraEstado.ResumeLayout(false);
            barraEstado.PerformLayout();
            barraHerramientas.ResumeLayout(false);
            barraHerramientas.PerformLayout();
            menuPrincipal.ResumeLayout(false);
            menuPrincipal.PerformLayout();
            panelEncabezado.ResumeLayout(false);
            panelEncabezado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelEncabezado;
        private Label lblEncabezado;
        private Label lblSubtitulo;
        private MenuStrip menuPrincipal;
        private ToolStrip barraHerramientas;
        private ToolStripMenuItem btnMenuVehiculos;
        private ToolStripButton toolVehiculos;
        private ToolStripMenuItem btnMenuClientes;
        private ToolStripButton toolClientes;
        private ToolStripMenuItem btnMenuAlquileres;
        private ToolStripButton toolAlquileres;
        private ToolStripMenuItem btnSalir;
        private ToolStripButton toolSalir;
        private StatusStrip barraEstado;
        private ToolStripStatusLabel estadoUsuario;
        private ToolStripStatusLabel estadoRol;
        private ToolStripStatusLabel estadoFecha;
        private System.Windows.Forms.Timer relojEstado;
    }
}
