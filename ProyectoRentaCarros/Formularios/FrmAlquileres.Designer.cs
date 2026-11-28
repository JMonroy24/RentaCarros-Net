namespace ProyectoRentaCarros.Formularios
{
    partial class FrmAlquileres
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
            campoIdAlquiler = new Panel();
            lblIdAlquiler = new Label();
            txtIdAlquiler = new TextBox();
            campoCliente = new Panel();
            lblCliente = new Label();
            cmbCliente = new ComboBox();
            campoVehiculo = new Panel();
            lblVehiculo = new Label();
            cmbVehiculo = new ComboBox();
            campoFechaInicio = new Panel();
            lblFechaInicio = new Label();
            dtpFechaInicio = new DateTimePicker();
            campoFechaFin = new Panel();
            lblFechaFin = new Label();
            dtpFechaFin = new DateTimePicker();
            campoPrecioDia = new Panel();
            lblPrecioDia = new Label();
            txtPrecioDia = new TextBox();
            panelAcciones = new Panel();
            campoTotalPagar = new Panel();
            lblTotalPagar = new Label();
            txtTotalPagar = new TextBox();
            btnCalcular = new Button();
            btnRegistrar = new Button();
            btnDevolver = new Button();
            btnLimpiar = new Button();
            grupoListado = new GroupBox();
            dgvAlquileres = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvAlquileres).BeginInit();
            panelEncabezado.SuspendLayout();
            panelContenido.SuspendLayout();
            grupoDatos.SuspendLayout();
            tablaCampos.SuspendLayout();
            campoIdAlquiler.SuspendLayout();
            campoCliente.SuspendLayout();
            campoVehiculo.SuspendLayout();
            campoFechaInicio.SuspendLayout();
            campoFechaFin.SuspendLayout();
            campoPrecioDia.SuspendLayout();
            panelAcciones.SuspendLayout();
            campoTotalPagar.SuspendLayout();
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
            lblEncabezado.Text = "Alquileres";
            // lblSubtitulo
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Location = new Point(26, 51);
            lblSubtitulo.Font = new Font("Segoe UI", 9.5F);
            lblSubtitulo.ForeColor = Color.FromArgb(200, 217, 237);
            lblSubtitulo.Text = "Registra una renta o selecciona un alquiler del historial para devolver el vehículo.";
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
            grupoDatos.Text = "Datos del alquiler";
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
            // campoIdAlquiler
            campoIdAlquiler.Name = "campoIdAlquiler";
            campoIdAlquiler.Dock = DockStyle.Fill;
            campoIdAlquiler.Margin = new Padding(8, 3, 12, 6);
            campoIdAlquiler.Padding = new Padding(0, 0, 0, 6);
            // lblIdAlquiler
            lblIdAlquiler.Name = "lblIdAlquiler";
            lblIdAlquiler.Dock = DockStyle.Top;
            lblIdAlquiler.Height = 24;
            lblIdAlquiler.Text = "ID seleccionado";
            lblIdAlquiler.ForeColor = Color.FromArgb(95, 108, 125);
            // txtIdAlquiler
            txtIdAlquiler.Name = "txtIdAlquiler";
            txtIdAlquiler.Dock = DockStyle.Bottom;
            txtIdAlquiler.TabIndex = 8;
            txtIdAlquiler.BorderStyle = BorderStyle.FixedSingle;
            txtIdAlquiler.ReadOnly = true;
            txtIdAlquiler.BackColor = Color.FromArgb(242, 245, 249);
            // campoCliente
            campoCliente.Name = "campoCliente";
            campoCliente.Dock = DockStyle.Fill;
            campoCliente.Margin = new Padding(8, 3, 12, 6);
            campoCliente.Padding = new Padding(0, 0, 0, 6);
            // lblCliente
            lblCliente.Name = "lblCliente";
            lblCliente.Dock = DockStyle.Top;
            lblCliente.Height = 24;
            lblCliente.Text = "Cliente";
            lblCliente.ForeColor = Color.FromArgb(95, 108, 125);
            // cmbCliente
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Dock = DockStyle.Bottom;
            cmbCliente.TabIndex = 11;
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.FormattingEnabled = true;
            // campoVehiculo
            campoVehiculo.Name = "campoVehiculo";
            campoVehiculo.Dock = DockStyle.Fill;
            campoVehiculo.Margin = new Padding(8, 3, 12, 6);
            campoVehiculo.Padding = new Padding(0, 0, 0, 6);
            // lblVehiculo
            lblVehiculo.Name = "lblVehiculo";
            lblVehiculo.Dock = DockStyle.Top;
            lblVehiculo.Height = 24;
            lblVehiculo.Text = "Vehículo disponible";
            lblVehiculo.ForeColor = Color.FromArgb(95, 108, 125);
            // cmbVehiculo
            cmbVehiculo.Name = "cmbVehiculo";
            cmbVehiculo.Dock = DockStyle.Bottom;
            cmbVehiculo.TabIndex = 14;
            cmbVehiculo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVehiculo.FormattingEnabled = true;
            cmbVehiculo.SelectedIndexChanged += cmbVehiculo_SelectedIndexChanged;
            // campoFechaInicio
            campoFechaInicio.Name = "campoFechaInicio";
            campoFechaInicio.Dock = DockStyle.Fill;
            campoFechaInicio.Margin = new Padding(8, 3, 12, 6);
            campoFechaInicio.Padding = new Padding(0, 0, 0, 6);
            // lblFechaInicio
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Dock = DockStyle.Top;
            lblFechaInicio.Height = 24;
            lblFechaInicio.Text = "Fecha de inicio";
            lblFechaInicio.ForeColor = Color.FromArgb(95, 108, 125);
            // dtpFechaInicio
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Dock = DockStyle.Bottom;
            dtpFechaInicio.TabIndex = 17;
            dtpFechaInicio.Format = DateTimePickerFormat.Short;
            dtpFechaInicio.ValueChanged += fechas_ValueChanged;
            // campoFechaFin
            campoFechaFin.Name = "campoFechaFin";
            campoFechaFin.Dock = DockStyle.Fill;
            campoFechaFin.Margin = new Padding(8, 3, 12, 6);
            campoFechaFin.Padding = new Padding(0, 0, 0, 6);
            // lblFechaFin
            lblFechaFin.Name = "lblFechaFin";
            lblFechaFin.Dock = DockStyle.Top;
            lblFechaFin.Height = 24;
            lblFechaFin.Text = "Fecha de devolución";
            lblFechaFin.ForeColor = Color.FromArgb(95, 108, 125);
            // dtpFechaFin
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Dock = DockStyle.Bottom;
            dtpFechaFin.TabIndex = 20;
            dtpFechaFin.Format = DateTimePickerFormat.Short;
            dtpFechaFin.ValueChanged += fechas_ValueChanged;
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
            txtPrecioDia.ReadOnly = true;
            txtPrecioDia.BackColor = Color.FromArgb(242, 245, 249);
            // panelAcciones
            panelAcciones.Name = "panelAcciones";
            panelAcciones.Dock = DockStyle.Bottom;
            panelAcciones.Height = 54;
            panelAcciones.Font = new Font("Segoe UI", 10F);
            // campoTotalPagar
            campoTotalPagar.Name = "campoTotalPagar";
            campoTotalPagar.Dock = DockStyle.Right;
            campoTotalPagar.Width = 280;
            campoTotalPagar.Padding = new Padding(8, 0, 8, 2);
            // lblTotalPagar
            lblTotalPagar.Name = "lblTotalPagar";
            lblTotalPagar.Dock = DockStyle.Top;
            lblTotalPagar.Height = 24;
            lblTotalPagar.Text = "Total a pagar ($)";
            lblTotalPagar.ForeColor = Color.FromArgb(95, 108, 125);
            // txtTotalPagar
            txtTotalPagar.Name = "txtTotalPagar";
            txtTotalPagar.Dock = DockStyle.Bottom;
            txtTotalPagar.TabIndex = 27;
            txtTotalPagar.BorderStyle = BorderStyle.FixedSingle;
            txtTotalPagar.ReadOnly = true;
            txtTotalPagar.BackColor = Color.FromArgb(242, 245, 249);
            // btnCalcular
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Location = new Point(8, 8);
            btnCalcular.Size = new Size(160, 38);
            btnCalcular.Text = "Calcular total";
            btnCalcular.FlatStyle = FlatStyle.Flat;
            btnCalcular.FlatAppearance.BorderSize = 0;
            btnCalcular.BackColor = Color.FromArgb(33, 128, 95);
            btnCalcular.ForeColor = Color.White;
            btnCalcular.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCalcular.Padding = new Padding(8, 0, 6, 0);
            btnCalcular.Cursor = Cursors.Hand;
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;
            // btnRegistrar
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Location = new Point(180, 8);
            btnRegistrar.Size = new Size(150, 38);
            btnRegistrar.Text = "Registrar";
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.BackColor = Color.FromArgb(37, 99, 180);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRegistrar.Padding = new Padding(8, 0, 6, 0);
            btnRegistrar.Cursor = Cursors.Hand;
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // btnDevolver
            btnDevolver.Name = "btnDevolver";
            btnDevolver.Location = new Point(342, 8);
            btnDevolver.Size = new Size(210, 38);
            btnDevolver.Text = "Devolver Vehículo";
            btnDevolver.FlatStyle = FlatStyle.Flat;
            btnDevolver.FlatAppearance.BorderSize = 0;
            btnDevolver.BackColor = Color.FromArgb(180, 110, 16);
            btnDevolver.ForeColor = Color.White;
            btnDevolver.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDevolver.Padding = new Padding(8, 0, 6, 0);
            btnDevolver.Cursor = Cursors.Hand;
            btnDevolver.UseVisualStyleBackColor = false;
            btnDevolver.Click += btnDevolver_Click;
            // btnLimpiar
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Location = new Point(564, 8);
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
            // grupoListado
            grupoListado.Name = "grupoListado";
            grupoListado.Location = new Point(24, 272);
            grupoListado.Size = new Size(1112, 400);
            grupoListado.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grupoListado.Text = "Historial de alquileres · selecciona una fila para devolver";
            grupoListado.Padding = new Padding(12, 26, 12, 12);
            grupoListado.BackColor = Color.White;
            grupoListado.Font = new Font("Segoe UI", 10F);
            // dgvAlquileres
            dgvAlquileres.Name = "dgvAlquileres";
            dgvAlquileres.Dock = DockStyle.Fill;
            dgvAlquileres.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAlquileres.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvAlquileres.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlquileres.AllowUserToAddRows = false;
            dgvAlquileres.AllowUserToDeleteRows = false;
            dgvAlquileres.AllowUserToResizeRows = false;
            dgvAlquileres.ReadOnly = true;
            dgvAlquileres.MultiSelect = false;
            dgvAlquileres.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAlquileres.RowHeadersVisible = false;
            dgvAlquileres.BackgroundColor = Color.White;
            dgvAlquileres.BorderStyle = BorderStyle.None;
            dgvAlquileres.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvAlquileres.GridColor = Color.FromArgb(231, 236, 242);
            dgvAlquileres.EnableHeadersVisualStyles = false;
            dgvAlquileres.RowTemplate.Height = 34;
            dgvAlquileres.Font = new Font("Segoe UI", 10F);
            dgvAlquileres.SelectionChanged += dgvAlquileres_SelectionChanged;
            dgvAlquileres.ColumnHeadersDefaultCellStyle = estiloEncabezados;
            dgvAlquileres.DefaultCellStyle = estiloCeldas;
            dgvAlquileres.AlternatingRowsDefaultCellStyle = estiloAlternas;
            btnDevolver.Enabled = false;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(242, 245, 249);
            ForeColor = Color.FromArgb(35, 52, 72);
            ClientSize = new Size(1160, 760);
            Name = "FrmAlquileres";
            Text = "Alquileres | Renta de Carros";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1080, 720);
            panelEncabezado.Controls.Add(lblEncabezado);
            panelEncabezado.Controls.Add(lblSubtitulo);
            panelContenido.Controls.Add(grupoDatos);
            grupoDatos.Controls.Add(tablaCampos);
            tablaCampos.Controls.Add(campoIdAlquiler, 0, 0);
            campoIdAlquiler.Controls.Add(lblIdAlquiler);
            campoIdAlquiler.Controls.Add(txtIdAlquiler);
            tablaCampos.Controls.Add(campoCliente, 1, 0);
            campoCliente.Controls.Add(lblCliente);
            campoCliente.Controls.Add(cmbCliente);
            tablaCampos.Controls.Add(campoVehiculo, 2, 0);
            campoVehiculo.Controls.Add(lblVehiculo);
            campoVehiculo.Controls.Add(cmbVehiculo);
            tablaCampos.Controls.Add(campoFechaInicio, 0, 1);
            campoFechaInicio.Controls.Add(lblFechaInicio);
            campoFechaInicio.Controls.Add(dtpFechaInicio);
            tablaCampos.Controls.Add(campoFechaFin, 1, 1);
            campoFechaFin.Controls.Add(lblFechaFin);
            campoFechaFin.Controls.Add(dtpFechaFin);
            tablaCampos.Controls.Add(campoPrecioDia, 2, 1);
            campoPrecioDia.Controls.Add(lblPrecioDia);
            campoPrecioDia.Controls.Add(txtPrecioDia);
            grupoDatos.Controls.Add(panelAcciones);
            panelAcciones.Controls.Add(campoTotalPagar);
            campoTotalPagar.Controls.Add(lblTotalPagar);
            campoTotalPagar.Controls.Add(txtTotalPagar);
            panelAcciones.Controls.Add(btnCalcular);
            panelAcciones.Controls.Add(btnRegistrar);
            panelAcciones.Controls.Add(btnDevolver);
            panelAcciones.Controls.Add(btnLimpiar);
            panelContenido.Controls.Add(grupoListado);
            grupoListado.Controls.Add(dgvAlquileres);
            Controls.Add(panelContenido);
            Controls.Add(panelEncabezado);
            Load += FrmAlquileres_Load;
            Activated += FrmAlquileres_Activated;
            ((System.ComponentModel.ISupportInitialize)dgvAlquileres).EndInit();
            grupoListado.ResumeLayout(false);
            grupoListado.PerformLayout();
            campoTotalPagar.ResumeLayout(false);
            campoTotalPagar.PerformLayout();
            panelAcciones.ResumeLayout(false);
            panelAcciones.PerformLayout();
            campoPrecioDia.ResumeLayout(false);
            campoPrecioDia.PerformLayout();
            campoFechaFin.ResumeLayout(false);
            campoFechaFin.PerformLayout();
            campoFechaInicio.ResumeLayout(false);
            campoFechaInicio.PerformLayout();
            campoVehiculo.ResumeLayout(false);
            campoVehiculo.PerformLayout();
            campoCliente.ResumeLayout(false);
            campoCliente.PerformLayout();
            campoIdAlquiler.ResumeLayout(false);
            campoIdAlquiler.PerformLayout();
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
        private Panel campoIdAlquiler;
        private Label lblIdAlquiler;
        private TextBox txtIdAlquiler;
        private Panel campoCliente;
        private Label lblCliente;
        private ComboBox cmbCliente;
        private Panel campoVehiculo;
        private Label lblVehiculo;
        private ComboBox cmbVehiculo;
        private Panel campoFechaInicio;
        private Label lblFechaInicio;
        private DateTimePicker dtpFechaInicio;
        private Panel campoFechaFin;
        private Label lblFechaFin;
        private DateTimePicker dtpFechaFin;
        private Panel campoPrecioDia;
        private Label lblPrecioDia;
        private TextBox txtPrecioDia;
        private Panel panelAcciones;
        private Panel campoTotalPagar;
        private Label lblTotalPagar;
        private TextBox txtTotalPagar;
        private Button btnCalcular;
        private Button btnRegistrar;
        private Button btnDevolver;
        private Button btnLimpiar;
        private GroupBox grupoListado;
        private DataGridView dgvAlquileres;
    }
}
