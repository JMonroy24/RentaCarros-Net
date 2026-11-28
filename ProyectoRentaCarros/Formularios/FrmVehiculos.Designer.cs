namespace ProyectoRentaCarros.Formularios
{
    partial class FrmVehiculos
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
            campoIdVehiculo = new Panel();
            lblIdVehiculo = new Label();
            txtIdVehiculo = new TextBox();
            campoPlaca = new Panel();
            lblPlaca = new Label();
            txtPlaca = new TextBox();
            campoMarca = new Panel();
            lblMarca = new Label();
            txtMarca = new TextBox();
            campoModelo = new Panel();
            lblModelo = new Label();
            txtModelo = new TextBox();
            campoAnio = new Panel();
            lblAnio = new Label();
            txtAnio = new TextBox();
            campoPrecioDia = new Panel();
            lblPrecioDia = new Label();
            txtPrecioDia = new TextBox();
            panelAcciones = new Panel();
            campoEstado = new Panel();
            lblEstado = new Label();
            cmbEstado = new ComboBox();
            btnGuardar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            grupoBusqueda = new GroupBox();
            txtBuscar = new TextBox();
            grupoListado = new GroupBox();
            dgvVehiculos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).BeginInit();
            panelEncabezado.SuspendLayout();
            panelContenido.SuspendLayout();
            grupoDatos.SuspendLayout();
            tablaCampos.SuspendLayout();
            campoIdVehiculo.SuspendLayout();
            campoPlaca.SuspendLayout();
            campoMarca.SuspendLayout();
            campoModelo.SuspendLayout();
            campoAnio.SuspendLayout();
            campoPrecioDia.SuspendLayout();
            panelAcciones.SuspendLayout();
            campoEstado.SuspendLayout();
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
            lblEncabezado.Text = "Vehículos";
            // lblSubtitulo
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Location = new Point(26, 51);
            lblSubtitulo.Font = new Font("Segoe UI", 9.5F);
            lblSubtitulo.ForeColor = Color.FromArgb(200, 217, 237);
            lblSubtitulo.Text = "Gestiona tu flota, precios diarios y disponibilidad.";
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
            // campoIdVehiculo
            campoIdVehiculo.Name = "campoIdVehiculo";
            campoIdVehiculo.Dock = DockStyle.Fill;
            campoIdVehiculo.Margin = new Padding(8, 3, 12, 6);
            campoIdVehiculo.Padding = new Padding(0, 0, 0, 6);
            // lblIdVehiculo
            lblIdVehiculo.Name = "lblIdVehiculo";
            lblIdVehiculo.Dock = DockStyle.Top;
            lblIdVehiculo.Height = 24;
            lblIdVehiculo.Text = "ID del vehículo";
            lblIdVehiculo.ForeColor = Color.FromArgb(95, 108, 125);
            // txtIdVehiculo
            txtIdVehiculo.Name = "txtIdVehiculo";
            txtIdVehiculo.Dock = DockStyle.Bottom;
            txtIdVehiculo.TabIndex = 8;
            txtIdVehiculo.BorderStyle = BorderStyle.FixedSingle;
            txtIdVehiculo.ReadOnly = true;
            txtIdVehiculo.BackColor = Color.FromArgb(242, 245, 249);
            // campoPlaca
            campoPlaca.Name = "campoPlaca";
            campoPlaca.Dock = DockStyle.Fill;
            campoPlaca.Margin = new Padding(8, 3, 12, 6);
            campoPlaca.Padding = new Padding(0, 0, 0, 6);
            // lblPlaca
            lblPlaca.Name = "lblPlaca";
            lblPlaca.Dock = DockStyle.Top;
            lblPlaca.Height = 24;
            lblPlaca.Text = "Placa";
            lblPlaca.ForeColor = Color.FromArgb(95, 108, 125);
            // txtPlaca
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Dock = DockStyle.Bottom;
            txtPlaca.TabIndex = 11;
            txtPlaca.BorderStyle = BorderStyle.FixedSingle;
            txtPlaca.MaxLength = 15;
            // campoMarca
            campoMarca.Name = "campoMarca";
            campoMarca.Dock = DockStyle.Fill;
            campoMarca.Margin = new Padding(8, 3, 12, 6);
            campoMarca.Padding = new Padding(0, 0, 0, 6);
            // lblMarca
            lblMarca.Name = "lblMarca";
            lblMarca.Dock = DockStyle.Top;
            lblMarca.Height = 24;
            lblMarca.Text = "Marca";
            lblMarca.ForeColor = Color.FromArgb(95, 108, 125);
            // txtMarca
            txtMarca.Name = "txtMarca";
            txtMarca.Dock = DockStyle.Bottom;
            txtMarca.TabIndex = 14;
            txtMarca.BorderStyle = BorderStyle.FixedSingle;
            txtMarca.MaxLength = 50;
            // campoModelo
            campoModelo.Name = "campoModelo";
            campoModelo.Dock = DockStyle.Fill;
            campoModelo.Margin = new Padding(8, 3, 12, 6);
            campoModelo.Padding = new Padding(0, 0, 0, 6);
            // lblModelo
            lblModelo.Name = "lblModelo";
            lblModelo.Dock = DockStyle.Top;
            lblModelo.Height = 24;
            lblModelo.Text = "Modelo";
            lblModelo.ForeColor = Color.FromArgb(95, 108, 125);
            // txtModelo
            txtModelo.Name = "txtModelo";
            txtModelo.Dock = DockStyle.Bottom;
            txtModelo.TabIndex = 17;
            txtModelo.BorderStyle = BorderStyle.FixedSingle;
            txtModelo.MaxLength = 50;
            // campoAnio
            campoAnio.Name = "campoAnio";
            campoAnio.Dock = DockStyle.Fill;
            campoAnio.Margin = new Padding(8, 3, 12, 6);
            campoAnio.Padding = new Padding(0, 0, 0, 6);
            // lblAnio
            lblAnio.Name = "lblAnio";
            lblAnio.Dock = DockStyle.Top;
            lblAnio.Height = 24;
            lblAnio.Text = "Año";
            lblAnio.ForeColor = Color.FromArgb(95, 108, 125);
            // txtAnio
            txtAnio.Name = "txtAnio";
            txtAnio.Dock = DockStyle.Bottom;
            txtAnio.TabIndex = 20;
            txtAnio.BorderStyle = BorderStyle.FixedSingle;
            txtAnio.MaxLength = 4;
            // campoPrecioDia
            campoPrecioDia.Name = "campoPrecioDia";
            campoPrecioDia.Dock = DockStyle.Fill;
            campoPrecioDia.Margin = new Padding(8, 3, 12, 6);
            campoPrecioDia.Padding = new Padding(0, 0, 0, 6);
            // lblPrecioDia
            lblPrecioDia.Name = "lblPrecioDia";
            lblPrecioDia.Dock = DockStyle.Top;
            lblPrecioDia.Height = 24;
            lblPrecioDia.Text = "Precio por día ($)";
            lblPrecioDia.ForeColor = Color.FromArgb(95, 108, 125);
            // txtPrecioDia
            txtPrecioDia.Name = "txtPrecioDia";
            txtPrecioDia.Dock = DockStyle.Bottom;
            txtPrecioDia.TabIndex = 23;
            txtPrecioDia.BorderStyle = BorderStyle.FixedSingle;
            // panelAcciones
            panelAcciones.Name = "panelAcciones";
            panelAcciones.Dock = DockStyle.Bottom;
            panelAcciones.Height = 54;
            panelAcciones.Font = new Font("Segoe UI", 10F);
            // campoEstado
            campoEstado.Name = "campoEstado";
            campoEstado.Dock = DockStyle.Right;
            campoEstado.Width = 280;
            campoEstado.Padding = new Padding(8, 0, 8, 2);
            // lblEstado
            lblEstado.Name = "lblEstado";
            lblEstado.Dock = DockStyle.Top;
            lblEstado.Height = 24;
            lblEstado.Text = "Estado";
            lblEstado.ForeColor = Color.FromArgb(95, 108, 125);
            // cmbEstado
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Dock = DockStyle.Bottom;
            cmbEstado.TabIndex = 27;
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Items.AddRange(new object[] { "Disponible", "Rentado" });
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
            grupoBusqueda.Text = "Buscar por placa, marca o modelo";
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
            // dgvVehiculos
            dgvVehiculos.Name = "dgvVehiculos";
            dgvVehiculos.Dock = DockStyle.Fill;
            dgvVehiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVehiculos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvVehiculos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVehiculos.AllowUserToAddRows = false;
            dgvVehiculos.AllowUserToDeleteRows = false;
            dgvVehiculos.AllowUserToResizeRows = false;
            dgvVehiculos.ReadOnly = true;
            dgvVehiculos.MultiSelect = false;
            dgvVehiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehiculos.RowHeadersVisible = false;
            dgvVehiculos.BackgroundColor = Color.White;
            dgvVehiculos.BorderStyle = BorderStyle.None;
            dgvVehiculos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvVehiculos.GridColor = Color.FromArgb(231, 236, 242);
            dgvVehiculos.EnableHeadersVisualStyles = false;
            dgvVehiculos.RowTemplate.Height = 34;
            dgvVehiculos.Font = new Font("Segoe UI", 10F);
            dgvVehiculos.CellClick += dgvVehiculos_CellClick;
            dgvVehiculos.ColumnHeadersDefaultCellStyle = estiloEncabezados;
            dgvVehiculos.DefaultCellStyle = estiloCeldas;
            dgvVehiculos.AlternatingRowsDefaultCellStyle = estiloAlternas;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(242, 245, 249);
            ForeColor = Color.FromArgb(35, 52, 72);
            ClientSize = new Size(1160, 760);
            Name = "FrmVehiculos";
            Text = "Vehículos | Renta de Carros";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1080, 720);
            panelEncabezado.Controls.Add(lblEncabezado);
            panelEncabezado.Controls.Add(lblSubtitulo);
            panelContenido.Controls.Add(grupoDatos);
            grupoDatos.Controls.Add(tablaCampos);
            tablaCampos.Controls.Add(campoIdVehiculo, 0, 0);
            campoIdVehiculo.Controls.Add(lblIdVehiculo);
            campoIdVehiculo.Controls.Add(txtIdVehiculo);
            tablaCampos.Controls.Add(campoPlaca, 1, 0);
            campoPlaca.Controls.Add(lblPlaca);
            campoPlaca.Controls.Add(txtPlaca);
            tablaCampos.Controls.Add(campoMarca, 2, 0);
            campoMarca.Controls.Add(lblMarca);
            campoMarca.Controls.Add(txtMarca);
            tablaCampos.Controls.Add(campoModelo, 0, 1);
            campoModelo.Controls.Add(lblModelo);
            campoModelo.Controls.Add(txtModelo);
            tablaCampos.Controls.Add(campoAnio, 1, 1);
            campoAnio.Controls.Add(lblAnio);
            campoAnio.Controls.Add(txtAnio);
            tablaCampos.Controls.Add(campoPrecioDia, 2, 1);
            campoPrecioDia.Controls.Add(lblPrecioDia);
            campoPrecioDia.Controls.Add(txtPrecioDia);
            grupoDatos.Controls.Add(panelAcciones);
            panelAcciones.Controls.Add(campoEstado);
            campoEstado.Controls.Add(lblEstado);
            campoEstado.Controls.Add(cmbEstado);
            panelAcciones.Controls.Add(btnGuardar);
            panelAcciones.Controls.Add(btnActualizar);
            panelAcciones.Controls.Add(btnEliminar);
            panelAcciones.Controls.Add(btnLimpiar);
            panelContenido.Controls.Add(grupoBusqueda);
            grupoBusqueda.Controls.Add(txtBuscar);
            panelContenido.Controls.Add(grupoListado);
            grupoListado.Controls.Add(dgvVehiculos);
            Controls.Add(panelContenido);
            Controls.Add(panelEncabezado);
            Load += FrmVehiculos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).EndInit();
            grupoListado.ResumeLayout(false);
            grupoListado.PerformLayout();
            grupoBusqueda.ResumeLayout(false);
            grupoBusqueda.PerformLayout();
            campoEstado.ResumeLayout(false);
            campoEstado.PerformLayout();
            panelAcciones.ResumeLayout(false);
            panelAcciones.PerformLayout();
            campoPrecioDia.ResumeLayout(false);
            campoPrecioDia.PerformLayout();
            campoAnio.ResumeLayout(false);
            campoAnio.PerformLayout();
            campoModelo.ResumeLayout(false);
            campoModelo.PerformLayout();
            campoMarca.ResumeLayout(false);
            campoMarca.PerformLayout();
            campoPlaca.ResumeLayout(false);
            campoPlaca.PerformLayout();
            campoIdVehiculo.ResumeLayout(false);
            campoIdVehiculo.PerformLayout();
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
        private Panel campoIdVehiculo;
        private Label lblIdVehiculo;
        private TextBox txtIdVehiculo;
        private Panel campoPlaca;
        private Label lblPlaca;
        private TextBox txtPlaca;
        private Panel campoMarca;
        private Label lblMarca;
        private TextBox txtMarca;
        private Panel campoModelo;
        private Label lblModelo;
        private TextBox txtModelo;
        private Panel campoAnio;
        private Label lblAnio;
        private TextBox txtAnio;
        private Panel campoPrecioDia;
        private Label lblPrecioDia;
        private TextBox txtPrecioDia;
        private Panel panelAcciones;
        private Panel campoEstado;
        private Label lblEstado;
        private ComboBox cmbEstado;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private GroupBox grupoBusqueda;
        private TextBox txtBuscar;
        private GroupBox grupoListado;
        private DataGridView dgvVehiculos;
    }
}
