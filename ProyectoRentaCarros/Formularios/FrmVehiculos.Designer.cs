namespace ProyectoRentaCarros.Formularios
{
    partial class FrmVehiculos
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
            lblIdVehiculo = new Label();
            lblPlaca = new Label();
            lblMarca = new Label();
            lblModelo = new Label();
            lblAnio = new Label();
            lblPrecioDia = new Label();
            lblEstado = new Label();
            txtIdVehiculo = new TextBox();
            txtPlaca = new TextBox();
            txtMarca = new TextBox();
            txtModelo = new TextBox();
            txtAnio = new TextBox();
            txtPrecioDia = new TextBox();
            cmbEstado = new ComboBox();
            btnGuardar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            dgvVehiculos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).BeginInit();
            SuspendLayout();
            // 
            // lblIdVehiculo
            // 
            lblIdVehiculo.AutoSize = true;
            lblIdVehiculo.Location = new Point(24, 23);
            lblIdVehiculo.Name = "lblIdVehiculo";
            lblIdVehiculo.Size = new Size(21, 15);
            lblIdVehiculo.TabIndex = 0;
            lblIdVehiculo.Text = "ID:";
            // 
            // lblPlaca
            // 
            lblPlaca.AutoSize = true;
            lblPlaca.Location = new Point(24, 58);
            lblPlaca.Name = "lblPlaca";
            lblPlaca.Size = new Size(38, 15);
            lblPlaca.TabIndex = 1;
            lblPlaca.Text = "Placa:";
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(24, 93);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(43, 15);
            lblMarca.TabIndex = 2;
            lblMarca.Text = "Marca:";
            // 
            // lblModelo
            // 
            lblModelo.AutoSize = true;
            lblModelo.Location = new Point(24, 128);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(51, 15);
            lblModelo.TabIndex = 3;
            lblModelo.Text = "Modelo:";
            // 
            // lblAnio
            // 
            lblAnio.AutoSize = true;
            lblAnio.Location = new Point(310, 23);
            lblAnio.Name = "lblAnio";
            lblAnio.Size = new Size(32, 15);
            lblAnio.TabIndex = 4;
            lblAnio.Text = "Año:";
            // 
            // lblPrecioDia
            // 
            lblPrecioDia.AutoSize = true;
            lblPrecioDia.Location = new Point(310, 58);
            lblPrecioDia.Name = "lblPrecioDia";
            lblPrecioDia.Size = new Size(65, 15);
            lblPrecioDia.TabIndex = 5;
            lblPrecioDia.Text = "Precio/Día:";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(310, 93);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(45, 15);
            lblEstado.TabIndex = 6;
            lblEstado.Text = "Estado:";
            // 
            // txtIdVehiculo
            // 
            txtIdVehiculo.Location = new Point(95, 20);
            txtIdVehiculo.Name = "txtIdVehiculo";
            txtIdVehiculo.ReadOnly = true;
            txtIdVehiculo.Size = new Size(100, 23);
            txtIdVehiculo.TabIndex = 7;
            // 
            // txtPlaca
            // 
            txtPlaca.Location = new Point(95, 55);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(180, 23);
            txtPlaca.TabIndex = 8;
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(95, 90);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(180, 23);
            txtMarca.TabIndex = 9;
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(95, 125);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(180, 23);
            txtModelo.TabIndex = 10;
            // 
            // txtAnio
            // 
            txtAnio.Location = new Point(390, 20);
            txtAnio.Name = "txtAnio";
            txtAnio.Size = new Size(180, 23);
            txtAnio.TabIndex = 11;
            // 
            // txtPrecioDia
            // 
            txtPrecioDia.Location = new Point(390, 55);
            txtPrecioDia.Name = "txtPrecioDia";
            txtPrecioDia.Size = new Size(180, 23);
            txtPrecioDia.TabIndex = 12;
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Items.AddRange(new object[] { "Disponible", "Rentado" });
            cmbEstado.Location = new Point(390, 90);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(180, 23);
            cmbEstado.TabIndex = 13;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(620, 20);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(120, 30);
            btnGuardar.TabIndex = 14;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(620, 56);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(120, 30);
            btnActualizar.TabIndex = 15;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(620, 92);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(120, 30);
            btnEliminar.TabIndex = 16;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(620, 128);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(120, 30);
            btnLimpiar.TabIndex = 17;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // dgvVehiculos
            // 
            dgvVehiculos.AllowUserToAddRows = false;
            dgvVehiculos.AllowUserToDeleteRows = false;
            dgvVehiculos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvVehiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVehiculos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVehiculos.Location = new Point(24, 178);
            dgvVehiculos.MultiSelect = false;
            dgvVehiculos.Name = "dgvVehiculos";
            dgvVehiculos.ReadOnly = true;
            dgvVehiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehiculos.Size = new Size(716, 260);
            dgvVehiculos.TabIndex = 18;
            dgvVehiculos.CellClick += dgvVehiculos_CellClick;
            // 
            // FrmVehiculos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(764, 461);
            Controls.Add(dgvVehiculos);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnGuardar);
            Controls.Add(cmbEstado);
            Controls.Add(txtPrecioDia);
            Controls.Add(txtAnio);
            Controls.Add(txtModelo);
            Controls.Add(txtMarca);
            Controls.Add(txtPlaca);
            Controls.Add(txtIdVehiculo);
            Controls.Add(lblEstado);
            Controls.Add(lblPrecioDia);
            Controls.Add(lblAnio);
            Controls.Add(lblModelo);
            Controls.Add(lblMarca);
            Controls.Add(lblPlaca);
            Controls.Add(lblIdVehiculo);
            Name = "FrmVehiculos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Vehículos";
            Load += FrmVehiculos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIdVehiculo;
        private Label lblPlaca;
        private Label lblMarca;
        private Label lblModelo;
        private Label lblAnio;
        private Label lblPrecioDia;
        private Label lblEstado;
        private TextBox txtIdVehiculo;
        private TextBox txtPlaca;
        private TextBox txtMarca;
        private TextBox txtModelo;
        private TextBox txtAnio;
        private TextBox txtPrecioDia;
        private ComboBox cmbEstado;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private DataGridView dgvVehiculos;
    }
}
