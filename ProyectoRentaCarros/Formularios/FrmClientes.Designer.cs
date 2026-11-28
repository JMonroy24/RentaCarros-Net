namespace ProyectoRentaCarros.Formularios
{
    partial class FrmClientes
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
            DataGridViewCellStyle estiloEncabezados = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloCeldas = new DataGridViewCellStyle();
            DataGridViewCellStyle estiloAlternas = new DataGridViewCellStyle();
            estiloEncabezados.BackColor = Color.FromArgb(24, 43, 65);
            estiloEncabezados.ForeColor = Color.White;
            estiloEncabezados.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            estiloEncabezados.Padding = new Padding(8);
            estiloEncabezados.WrapMode = DataGridViewTriState.True;
            estiloEncabezados.SelectionBackColor = Color.FromArgb(24, 43, 65);
            estiloEncabezados.SelectionForeColor = Color.White;
            estiloCeldas.BackColor = Color.White;
            estiloCeldas.ForeColor = Color.FromArgb(35, 52, 72);
            estiloCeldas.Padding = new Padding(6);
            estiloCeldas.SelectionBackColor = Color.FromArgb(216, 232, 251);
            estiloCeldas.SelectionForeColor = Color.FromArgb(35, 52, 72);
            estiloAlternas.BackColor = Color.FromArgb(242, 245, 249);
            panelEncabezado = new Panel();
            lblEncabezado = new Label();
            lblSubtitulo = new Label();
            panelContenido = new Panel();
            grupoDatos = new GroupBox();
            tablaCampos = new TableLayoutPanel();
            campoIdCliente = new Panel();
            lblIdCliente = new Label();
            txtIdCliente = new TextBox();
            campoDUI = new Panel();
            lblDUI = new Label();
            txtDUI = new MaskedTextBox();
            campoNombres = new Panel();
            lblNombres = new Label();
            txtNombres = new TextBox();
            campoApellidos = new Panel();
            lblApellidos = new Label();
            txtApellidos = new TextBox();
            campoTelefono = new Panel();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            campoLicencia = new Panel();
            lblLicencia = new Label();
            txtLicencia = new TextBox();
            panelAcciones = new Panel();
            btnGuardar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            grupoBusqueda = new GroupBox();
            txtBuscar = new TextBox();
            grupoListado = new GroupBox();
            dgvClientes = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            panelEncabezado.SuspendLayout();
            panelContenido.SuspendLayout();
            grupoDatos.SuspendLayout();
            tablaCampos.SuspendLayout();
            campoIdCliente.SuspendLayout();
            campoDUI.SuspendLayout();
            campoNombres.SuspendLayout();
            campoApellidos.SuspendLayout();
            campoTelefono.SuspendLayout();
            campoLicencia.SuspendLayout();
            panelAcciones.SuspendLayout();
            grupoBusqueda.SuspendLayout();
            grupoListado.SuspendLayout();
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
            lblEncabezado.Text = "Clientes";
            // lblSubtitulo
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Location = new Point(26, 51);
            lblSubtitulo.Font = new Font("Segoe UI", 9.5F);
            lblSubtitulo.ForeColor = Color.FromArgb(200, 217, 237);
            lblSubtitulo.Text = "Administra los datos y las licencias de tus clientes.";
            // panelContenido
            panelContenido.Name = "panelContenido";
            panelContenido.Dock = DockStyle.Fill;
            panelContenido.Location = new Point(0, 80);
            panelContenido.Size = new Size(1160, 680);
            panelContenido.Padding = new Padding(24);
            panelContenido.BackColor = Color.FromArgb(242, 245, 249);
            // grupoDatos
            grupoDatos.Name = "grupoDatos";
            grupoDatos.Location = new Point(24, 16);
            grupoDatos.Size = new Size(1112, 244);
            grupoDatos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grupoDatos.Text = "Datos del registro";
            grupoDatos.BackColor = Color.White;
            grupoDatos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grupoDatos.Padding = new Padding(12, 22, 12, 8);
            // tablaCampos
            tablaCampos.Name = "tablaCampos";
            tablaCampos.Dock = DockStyle.Fill;
            tablaCampos.ColumnCount = 3;
            tablaCampos.RowCount = 2;
            tablaCampos.Font = new Font("Segoe UI", 10F);
            tablaCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tablaCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tablaCampos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tablaCampos.RowStyles.Add(new RowStyle(SizeType.Percent, 50.00000F));
            tablaCampos.RowStyles.Add(new RowStyle(SizeType.Percent, 50.00000F));
            // campoIdCliente
            campoIdCliente.Name = "campoIdCliente";
            campoIdCliente.Dock = DockStyle.Fill;
            campoIdCliente.Margin = new Padding(8, 3, 12, 6);
            campoIdCliente.Padding = new Padding(0, 0, 0, 6);
            // lblIdCliente
            lblIdCliente.Name = "lblIdCliente";
            lblIdCliente.Dock = DockStyle.Top;
            lblIdCliente.Height = 24;
            lblIdCliente.Text = "ID del cliente";
            lblIdCliente.ForeColor = Color.FromArgb(95, 108, 125);
            // txtIdCliente
            txtIdCliente.Name = "txtIdCliente";
            txtIdCliente.Dock = DockStyle.Bottom;
            txtIdCliente.TabIndex = 8;
            txtIdCliente.BorderStyle = BorderStyle.FixedSingle;
            txtIdCliente.ReadOnly = true;
            txtIdCliente.BackColor = Color.FromArgb(242, 245, 249);
            // campoDUI
            campoDUI.Name = "campoDUI";
            campoDUI.Dock = DockStyle.Fill;
            campoDUI.Margin = new Padding(8, 3, 12, 6);
            campoDUI.Padding = new Padding(0, 0, 0, 6);
            // lblDUI
            lblDUI.Name = "lblDUI";
            lblDUI.Dock = DockStyle.Top;
            lblDUI.Height = 24;
            lblDUI.Text = "DUI";
            lblDUI.ForeColor = Color.FromArgb(95, 108, 125);
            // txtDUI
            txtDUI.Name = "txtDUI";
            txtDUI.Dock = DockStyle.Bottom;
            txtDUI.TabIndex = 11;
            txtDUI.BorderStyle = BorderStyle.FixedSingle;
            txtDUI.Mask = "00000000-0";
            txtDUI.MaxLength = 10;
            // campoNombres
            campoNombres.Name = "campoNombres";
            campoNombres.Dock = DockStyle.Fill;
            campoNombres.Margin = new Padding(8, 3, 12, 6);
            campoNombres.Padding = new Padding(0, 0, 0, 6);
            // lblNombres
            lblNombres.Name = "lblNombres";
            lblNombres.Dock = DockStyle.Top;
            lblNombres.Height = 24;
            lblNombres.Text = "Nombres";
            lblNombres.ForeColor = Color.FromArgb(95, 108, 125);
            // txtNombres
            txtNombres.Name = "txtNombres";
            txtNombres.Dock = DockStyle.Bottom;
            txtNombres.TabIndex = 14;
            txtNombres.BorderStyle = BorderStyle.FixedSingle;
            txtNombres.MaxLength = 60;
            // campoApellidos
            campoApellidos.Name = "campoApellidos";
            campoApellidos.Dock = DockStyle.Fill;
            campoApellidos.Margin = new Padding(8, 3, 12, 6);
            campoApellidos.Padding = new Padding(0, 0, 0, 6);
            // lblApellidos
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Dock = DockStyle.Top;
            lblApellidos.Height = 24;
            lblApellidos.Text = "Apellidos";
            lblApellidos.ForeColor = Color.FromArgb(95, 108, 125);
            // txtApellidos
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Dock = DockStyle.Bottom;
            txtApellidos.TabIndex = 17;
            txtApellidos.BorderStyle = BorderStyle.FixedSingle;
            txtApellidos.MaxLength = 60;
            // campoTelefono
            campoTelefono.Name = "campoTelefono";
            campoTelefono.Dock = DockStyle.Fill;
            campoTelefono.Margin = new Padding(8, 3, 12, 6);
            campoTelefono.Padding = new Padding(0, 0, 0, 6);
            // lblTelefono
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Dock = DockStyle.Top;
            lblTelefono.Height = 24;
            lblTelefono.Text = "Teléfono";
            lblTelefono.ForeColor = Color.FromArgb(95, 108, 125);
            // txtTelefono
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Dock = DockStyle.Bottom;
            txtTelefono.TabIndex = 20;
            txtTelefono.BorderStyle = BorderStyle.FixedSingle;
            txtTelefono.MaxLength = 15;
            // campoLicencia
            campoLicencia.Name = "campoLicencia";
            campoLicencia.Dock = DockStyle.Fill;
            campoLicencia.Margin = new Padding(8, 3, 12, 6);
            campoLicencia.Padding = new Padding(0, 0, 0, 6);
            // lblLicencia
            lblLicencia.Name = "lblLicencia";
            lblLicencia.Dock = DockStyle.Top;
            lblLicencia.Height = 24;
            lblLicencia.Text = "Licencia";
            lblLicencia.ForeColor = Color.FromArgb(95, 108, 125);
            // txtLicencia
            txtLicencia.Name = "txtLicencia";
            txtLicencia.Dock = DockStyle.Bottom;
            txtLicencia.TabIndex = 23;
            txtLicencia.BorderStyle = BorderStyle.FixedSingle;
            txtLicencia.MaxLength = 20;
            // panelAcciones
            panelAcciones.Name = "panelAcciones";
            panelAcciones.Dock = DockStyle.Bottom;
            panelAcciones.Height = 54;
            panelAcciones.Font = new Font("Segoe UI", 10F);
            // btnGuardar
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Location = new Point(8, 8);
            btnGuardar.Size = new Size(145, 38);
            btnGuardar.Text = "Guardar";
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.BackColor = Color.FromArgb(37, 99, 180);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGuardar.Padding = new Padding(8, 0, 6, 0);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // btnActualizar
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Location = new Point(165, 8);
            btnActualizar.Size = new Size(145, 38);
            btnActualizar.Text = "Actualizar";
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.BackColor = Color.FromArgb(33, 128, 95);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnActualizar.Padding = new Padding(8, 0, 6, 0);
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // btnEliminar
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Location = new Point(322, 8);
            btnEliminar.Size = new Size(145, 38);
            btnEliminar.Text = "Eliminar";
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.BackColor = Color.FromArgb(190, 56, 65);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEliminar.Padding = new Padding(8, 0, 6, 0);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // btnLimpiar
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Location = new Point(479, 8);
            btnLimpiar.Size = new Size(145, 38);
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.BackColor = Color.FromArgb(95, 108, 125);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLimpiar.Padding = new Padding(8, 0, 6, 0);
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // grupoBusqueda
            grupoBusqueda.Name = "grupoBusqueda";
            grupoBusqueda.Location = new Point(24, 272);
            grupoBusqueda.Size = new Size(1112, 76);
            grupoBusqueda.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grupoBusqueda.BackColor = Color.White;
            grupoBusqueda.Text = "Buscar por DUI, nombre o apellido";
            grupoBusqueda.Padding = new Padding(16, 8, 16, 12);
            // txtBuscar
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Dock = DockStyle.Bottom;
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.PlaceholderText = "Escribe para filtrar los resultados…";
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // grupoListado
            grupoListado.Name = "grupoListado";
            grupoListado.Location = new Point(24, 360);
            grupoListado.Size = new Size(1112, 312);
            grupoListado.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grupoListado.Text = "Registros · selecciona una fila para editar";
            grupoListado.Padding = new Padding(12, 26, 12, 12);
            grupoListado.BackColor = Color.White;
            grupoListado.Font = new Font("Segoe UI", 10F);
            // dgvClientes
            dgvClientes.Name = "dgvClientes";
            dgvClientes.Dock = DockStyle.Fill;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.AllowUserToResizeRows = false;
            dgvClientes.ReadOnly = true;
            dgvClientes.MultiSelect = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.BackgroundColor = Color.White;
            dgvClientes.BorderStyle = BorderStyle.None;
            dgvClientes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvClientes.GridColor = Color.FromArgb(231, 236, 242);
            dgvClientes.EnableHeadersVisualStyles = false;
            dgvClientes.RowTemplate.Height = 34;
            dgvClientes.Font = new Font("Segoe UI", 10F);
            dgvClientes.CellClick += dgvClientes_CellClick;
            dgvClientes.ColumnHeadersDefaultCellStyle = estiloEncabezados;
            dgvClientes.DefaultCellStyle = estiloCeldas;
            dgvClientes.AlternatingRowsDefaultCellStyle = estiloAlternas;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(242, 245, 249);
            ForeColor = Color.FromArgb(35, 52, 72);
            ClientSize = new Size(1160, 760);
            Name = "FrmClientes";
            Text = "Clientes | Renta de Carros";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1080, 720);
            panelEncabezado.Controls.Add(lblEncabezado);
            panelEncabezado.Controls.Add(lblSubtitulo);
            panelContenido.Controls.Add(grupoDatos);
            grupoDatos.Controls.Add(tablaCampos);
            tablaCampos.Controls.Add(campoIdCliente, 0, 0);
            campoIdCliente.Controls.Add(lblIdCliente);
            campoIdCliente.Controls.Add(txtIdCliente);
            tablaCampos.Controls.Add(campoDUI, 1, 0);
            campoDUI.Controls.Add(lblDUI);
            campoDUI.Controls.Add(txtDUI);
            tablaCampos.Controls.Add(campoNombres, 2, 0);
            campoNombres.Controls.Add(lblNombres);
            campoNombres.Controls.Add(txtNombres);
            tablaCampos.Controls.Add(campoApellidos, 0, 1);
            campoApellidos.Controls.Add(lblApellidos);
            campoApellidos.Controls.Add(txtApellidos);
            tablaCampos.Controls.Add(campoTelefono, 1, 1);
            campoTelefono.Controls.Add(lblTelefono);
            campoTelefono.Controls.Add(txtTelefono);
            tablaCampos.Controls.Add(campoLicencia, 2, 1);
            campoLicencia.Controls.Add(lblLicencia);
            campoLicencia.Controls.Add(txtLicencia);
            grupoDatos.Controls.Add(panelAcciones);
            panelAcciones.Controls.Add(btnGuardar);
            panelAcciones.Controls.Add(btnActualizar);
            panelAcciones.Controls.Add(btnEliminar);
            panelAcciones.Controls.Add(btnLimpiar);
            panelContenido.Controls.Add(grupoBusqueda);
            grupoBusqueda.Controls.Add(txtBuscar);
            panelContenido.Controls.Add(grupoListado);
            grupoListado.Controls.Add(dgvClientes);
            Controls.Add(panelContenido);
            Controls.Add(panelEncabezado);
            Load += FrmClientes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            grupoListado.ResumeLayout(false);
            grupoListado.PerformLayout();
            grupoBusqueda.ResumeLayout(false);
            grupoBusqueda.PerformLayout();
            panelAcciones.ResumeLayout(false);
            panelAcciones.PerformLayout();
            campoLicencia.ResumeLayout(false);
            campoLicencia.PerformLayout();
            campoTelefono.ResumeLayout(false);
            campoTelefono.PerformLayout();
            campoApellidos.ResumeLayout(false);
            campoApellidos.PerformLayout();
            campoNombres.ResumeLayout(false);
            campoNombres.PerformLayout();
            campoDUI.ResumeLayout(false);
            campoDUI.PerformLayout();
            campoIdCliente.ResumeLayout(false);
            campoIdCliente.PerformLayout();
            tablaCampos.ResumeLayout(false);
            tablaCampos.PerformLayout();
            grupoDatos.ResumeLayout(false);
            grupoDatos.PerformLayout();
            panelContenido.ResumeLayout(false);
            panelContenido.PerformLayout();
            panelEncabezado.ResumeLayout(false);
            panelEncabezado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelEncabezado;
        private Label lblEncabezado;
        private Label lblSubtitulo;
        private Panel panelContenido;
        private GroupBox grupoDatos;
        private TableLayoutPanel tablaCampos;
        private Panel campoIdCliente;
        private Label lblIdCliente;
        private TextBox txtIdCliente;
        private Panel campoDUI;
        private Label lblDUI;
        private MaskedTextBox txtDUI;
        private Panel campoNombres;
        private Label lblNombres;
        private TextBox txtNombres;
        private Panel campoApellidos;
        private Label lblApellidos;
        private TextBox txtApellidos;
        private Panel campoTelefono;
        private Label lblTelefono;
        private TextBox txtTelefono;
        private Panel campoLicencia;
        private Label lblLicencia;
        private TextBox txtLicencia;
        private Panel panelAcciones;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private GroupBox grupoBusqueda;
        private TextBox txtBuscar;
        private GroupBox grupoListado;
        private DataGridView dgvClientes;
    }
}
