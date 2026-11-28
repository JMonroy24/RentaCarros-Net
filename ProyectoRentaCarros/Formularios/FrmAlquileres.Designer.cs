namespace ProyectoRentaCarros.Formularios
{
    partial class FrmAlquileres
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null!;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            lblIdAlquiler = new Label();
            lblCliente = new Label();
            lblVehiculo = new Label();
            lblFechaInicio = new Label();
            lblFechaFin = new Label();
            lblPrecioDia = new Label();
            lblTotalPagar = new Label();
            txtIdAlquiler = new TextBox();
            cmbCliente = new ComboBox();
            cmbVehiculo = new ComboBox();
            dtpFechaInicio = new DateTimePicker();
            dtpFechaFin = new DateTimePicker();
            txtPrecioDia = new TextBox();
            txtTotalPagar = new TextBox();
            btnCalcular = new Button();
            btnRegistrar = new Button();
            btnLimpiar = new Button();
            dgvAlquileres = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvAlquileres).BeginInit();
            SuspendLayout();
            // 
            // lblIdAlquiler
            // 
            lblIdAlquiler.AutoSize = true;
            lblIdAlquiler.Location = new Point(24, 23);
            lblIdAlquiler.Name = "lblIdAlquiler";
            lblIdAlquiler.Size = new Size(21, 15);
            lblIdAlquiler.TabIndex = 0;
            lblIdAlquiler.Text = "ID:";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(24, 58);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(47, 15);
            lblCliente.TabIndex = 1;
            lblCliente.Text = "Cliente:";
            // 
            // lblVehiculo
            // 
            lblVehiculo.AutoSize = true;
            lblVehiculo.Location = new Point(24, 93);
            lblVehiculo.Name = "lblVehiculo";
            lblVehiculo.Size = new Size(55, 15);
            lblVehiculo.TabIndex = 2;
            lblVehiculo.Text = "Vehículo:";
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.Location = new Point(24, 128);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Size = new Size(73, 15);
            lblFechaInicio.TabIndex = 3;
            lblFechaInicio.Text = "Fecha Inicio:";
            // 
            // lblFechaFin
            // 
            lblFechaFin.AutoSize = true;
            lblFechaFin.Location = new Point(350, 23);
            lblFechaFin.Name = "lblFechaFin";
            lblFechaFin.Size = new Size(60, 15);
            lblFechaFin.TabIndex = 4;
            lblFechaFin.Text = "Fecha Fin:";
            // 
            // lblPrecioDia
            // 
            lblPrecioDia.AutoSize = true;
            lblPrecioDia.Location = new Point(350, 58);
            lblPrecioDia.Name = "lblPrecioDia";
            lblPrecioDia.Size = new Size(65, 15);
            lblPrecioDia.TabIndex = 5;
            lblPrecioDia.Text = "Precio/Día:";
            // 
            // lblTotalPagar
            // 
            lblTotalPagar.AutoSize = true;
            lblTotalPagar.Location = new Point(350, 93);
            lblTotalPagar.Name = "lblTotalPagar";
            lblTotalPagar.Size = new Size(74, 15);
            lblTotalPagar.TabIndex = 6;
            lblTotalPagar.Text = "Total a Pagar:";
            // 
            // txtIdAlquiler
            // 
            txtIdAlquiler.Location = new Point(110, 20);
            txtIdAlquiler.Name = "txtIdAlquiler";
            txtIdAlquiler.ReadOnly = true;
            txtIdAlquiler.Size = new Size(100, 23);
            txtIdAlquiler.TabIndex = 7;
            // 
            // cmbCliente
            // 
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(110, 55);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(210, 23);
            cmbCliente.TabIndex = 8;
            // 
            // cmbVehiculo
            // 
            cmbVehiculo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVehiculo.FormattingEnabled = true;
            cmbVehiculo.Location = new Point(110, 90);
            cmbVehiculo.Name = "cmbVehiculo";
            cmbVehiculo.Size = new Size(210, 23);
            cmbVehiculo.TabIndex = 9;
            cmbVehiculo.SelectedIndexChanged += cmbVehiculo_SelectedIndexChanged;
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Format = DateTimePickerFormat.Short;
            dtpFechaInicio.Location = new Point(110, 125);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(210, 23);
            dtpFechaInicio.TabIndex = 10;
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Format = DateTimePickerFormat.Short;
            dtpFechaFin.Location = new Point(440, 20);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(165, 23);
            dtpFechaFin.TabIndex = 11;
            // 
            // txtPrecioDia
            // 
            txtPrecioDia.Location = new Point(440, 55);
            txtPrecioDia.Name = "txtPrecioDia";
            txtPrecioDia.ReadOnly = true;
            txtPrecioDia.Size = new Size(165, 23);
            txtPrecioDia.TabIndex = 12;
            // 
            // txtTotalPagar
            // 
            txtTotalPagar.Location = new Point(440, 90);
            txtTotalPagar.Name = "txtTotalPagar";
            txtTotalPagar.ReadOnly = true;
            txtTotalPagar.Size = new Size(165, 23);
            txtTotalPagar.TabIndex = 13;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(635, 20);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(125, 30);
            btnCalcular.TabIndex = 14;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(635, 56);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(125, 30);
            btnRegistrar.TabIndex = 15;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(635, 92);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(125, 30);
            btnLimpiar.TabIndex = 16;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // dgvAlquileres
            // 
            dgvAlquileres.AllowUserToAddRows = false;
            dgvAlquileres.AllowUserToDeleteRows = false;
            dgvAlquileres.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAlquileres.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAlquileres.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlquileres.Location = new Point(24, 175);
            dgvAlquileres.MultiSelect = false;
            dgvAlquileres.Name = "dgvAlquileres";
            dgvAlquileres.ReadOnly = true;
            dgvAlquileres.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAlquileres.Size = new Size(736, 260);
            dgvAlquileres.TabIndex = 17;
            // 
            // FrmAlquileres
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(dgvAlquileres);
            Controls.Add(btnLimpiar);
            Controls.Add(btnRegistrar);
            Controls.Add(btnCalcular);
            Controls.Add(txtTotalPagar);
            Controls.Add(txtPrecioDia);
            Controls.Add(dtpFechaFin);
            Controls.Add(dtpFechaInicio);
            Controls.Add(cmbVehiculo);
            Controls.Add(cmbCliente);
            Controls.Add(txtIdAlquiler);
            Controls.Add(lblTotalPagar);
            Controls.Add(lblPrecioDia);
            Controls.Add(lblFechaFin);
            Controls.Add(lblFechaInicio);
            Controls.Add(lblVehiculo);
            Controls.Add(lblCliente);
            Controls.Add(lblIdAlquiler);
            Name = "FrmAlquileres";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro de Alquileres";
            Load += FrmAlquileres_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAlquileres).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIdAlquiler;
        private Label lblCliente;
        private Label lblVehiculo;
        private Label lblFechaInicio;
        private Label lblFechaFin;
        private Label lblPrecioDia;
        private Label lblTotalPagar;
        private TextBox txtIdAlquiler;
        private ComboBox cmbCliente;
        private ComboBox cmbVehiculo;
        private DateTimePicker dtpFechaInicio;
        private DateTimePicker dtpFechaFin;
        private TextBox txtPrecioDia;
        private TextBox txtTotalPagar;
        private Button btnCalcular;
        private Button btnRegistrar;
        private Button btnLimpiar;
        private DataGridView dgvAlquileres;
    }
}
