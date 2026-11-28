namespace ProyectoRentaCarros.Formularios
{
    partial class FrmClientes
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
            lblIdCliente = new Label();
            lblDUI = new Label();
            lblNombres = new Label();
            lblApellidos = new Label();
            lblTelefono = new Label();
            lblLicencia = new Label();
            txtIdCliente = new TextBox();
            txtDUI = new MaskedTextBox();
            txtNombres = new TextBox();
            txtApellidos = new TextBox();
            txtTelefono = new TextBox();
            txtLicencia = new TextBox();
            btnGuardar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            dgvClientes = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // lblIdCliente
            // 
            lblIdCliente.AutoSize = true;
            lblIdCliente.Location = new Point(24, 23);
            lblIdCliente.Name = "lblIdCliente";
            lblIdCliente.Size = new Size(21, 15);
            lblIdCliente.TabIndex = 0;
            lblIdCliente.Text = "ID:";
            // 
            // lblDUI
            // 
            lblDUI.AutoSize = true;
            lblDUI.Location = new Point(24, 58);
            lblDUI.Name = "lblDUI";
            lblDUI.Size = new Size(29, 15);
            lblDUI.TabIndex = 1;
            lblDUI.Text = "DUI:";
            // 
            // lblNombres
            // 
            lblNombres.AutoSize = true;
            lblNombres.Location = new Point(24, 93);
            lblNombres.Name = "lblNombres";
            lblNombres.Size = new Size(59, 15);
            lblNombres.TabIndex = 2;
            lblNombres.Text = "Nombres:";
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Location = new Point(310, 23);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(59, 15);
            lblApellidos.TabIndex = 3;
            lblApellidos.Text = "Apellidos:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(310, 58);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(56, 15);
            lblTelefono.TabIndex = 4;
            lblTelefono.Text = "Teléfono:";
            // 
            // lblLicencia
            // 
            lblLicencia.AutoSize = true;
            lblLicencia.Location = new Point(310, 93);
            lblLicencia.Name = "lblLicencia";
            lblLicencia.Size = new Size(52, 15);
            lblLicencia.TabIndex = 5;
            lblLicencia.Text = "Licencia:";
            // 
            // txtIdCliente
            // 
            txtIdCliente.Location = new Point(95, 20);
            txtIdCliente.Name = "txtIdCliente";
            txtIdCliente.ReadOnly = true;
            txtIdCliente.Size = new Size(100, 23);
            txtIdCliente.TabIndex = 6;
            // 
            // txtDUI
            // 
            txtDUI.Location = new Point(95, 55);
            txtDUI.Mask = "00000000-0";
            txtDUI.Name = "txtDUI";
            txtDUI.Size = new Size(180, 23);
            txtDUI.TabIndex = 7;
            // 
            // txtNombres
            // 
            txtNombres.Location = new Point(95, 90);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(180, 23);
            txtNombres.TabIndex = 8;
            // 
            // txtApellidos
            // 
            txtApellidos.Location = new Point(385, 20);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(185, 23);
            txtApellidos.TabIndex = 9;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(385, 55);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(185, 23);
            txtTelefono.TabIndex = 10;
            // 
            // txtLicencia
            // 
            txtLicencia.Location = new Point(385, 90);
            txtLicencia.Name = "txtLicencia";
            txtLicencia.Size = new Size(185, 23);
            txtLicencia.TabIndex = 11;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(620, 20);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(120, 30);
            btnGuardar.TabIndex = 12;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(620, 56);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(120, 30);
            btnActualizar.TabIndex = 13;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(620, 92);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(120, 30);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(620, 128);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(120, 30);
            btnLimpiar.TabIndex = 15;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(24, 175);
            dgvClientes.MultiSelect = false;
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new Size(716, 260);
            dgvClientes.TabIndex = 16;
            dgvClientes.CellClick += dgvClientes_CellClick;
            // 
            // FrmClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(764, 461);
            Controls.Add(dgvClientes);
            Controls.Add(btnLimpiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnGuardar);
            Controls.Add(txtLicencia);
            Controls.Add(txtTelefono);
            Controls.Add(txtApellidos);
            Controls.Add(txtNombres);
            Controls.Add(txtDUI);
            Controls.Add(txtIdCliente);
            Controls.Add(lblLicencia);
            Controls.Add(lblTelefono);
            Controls.Add(lblApellidos);
            Controls.Add(lblNombres);
            Controls.Add(lblDUI);
            Controls.Add(lblIdCliente);
            Name = "FrmClientes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Clientes";
            Load += FrmClientes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIdCliente;
        private Label lblDUI;
        private Label lblNombres;
        private Label lblApellidos;
        private Label lblTelefono;
        private Label lblLicencia;
        private TextBox txtIdCliente;
        private MaskedTextBox txtDUI;
        private TextBox txtNombres;
        private TextBox txtApellidos;
        private TextBox txtTelefono;
        private TextBox txtLicencia;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private DataGridView dgvClientes;
    }
}
