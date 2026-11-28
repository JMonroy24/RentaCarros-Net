namespace ProyectoRentaCarros.Formularios
{
    partial class FrmMenuPrincipal
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null!;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            menuPrincipal = new MenuStrip();
            btnMenuVehiculos = new ToolStripMenuItem();
            btnMenuClientes = new ToolStripMenuItem();
            btnMenuAlquileres = new ToolStripMenuItem();
            btnSalir = new ToolStripMenuItem();
            menuPrincipal.SuspendLayout();
            SuspendLayout();
            // 
            // menuPrincipal
            // 
            menuPrincipal.Items.AddRange(new ToolStripItem[]
            {
                btnMenuVehiculos,
                btnMenuClientes,
                btnMenuAlquileres,
                btnSalir
            });
            menuPrincipal.Location = new Point(0, 0);
            menuPrincipal.Name = "menuPrincipal";
            menuPrincipal.Size = new Size(984, 24);
            menuPrincipal.TabIndex = 0;
            menuPrincipal.Text = "menuPrincipal";
            // 
            // btnMenuVehiculos
            // 
            btnMenuVehiculos.Name = "btnMenuVehiculos";
            btnMenuVehiculos.Size = new Size(71, 20);
            btnMenuVehiculos.Text = "Vehículos";
            btnMenuVehiculos.Click += btnMenuVehiculos_Click;
            // 
            // btnMenuClientes
            // 
            btnMenuClientes.Name = "btnMenuClientes";
            btnMenuClientes.Size = new Size(61, 20);
            btnMenuClientes.Text = "Clientes";
            btnMenuClientes.Click += btnMenuClientes_Click;
            // 
            // btnMenuAlquileres
            // 
            btnMenuAlquileres.Name = "btnMenuAlquileres";
            btnMenuAlquileres.Size = new Size(71, 20);
            btnMenuAlquileres.Text = "Alquileres";
            btnMenuAlquileres.Click += btnMenuAlquileres_Click;
            // 
            // btnSalir
            // 
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(41, 20);
            btnSalir.Text = "Salir";
            btnSalir.Click += btnSalir_Click;
            // 
            // FrmMenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 611);
            Controls.Add(menuPrincipal);
            IsMdiContainer = true;
            MainMenuStrip = menuPrincipal;
            Name = "FrmMenuPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menú Principal - Renta de Carros";
            WindowState = FormWindowState.Maximized;
            menuPrincipal.ResumeLayout(false);
            menuPrincipal.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuPrincipal;
        private ToolStripMenuItem btnMenuVehiculos;
        private ToolStripMenuItem btnMenuClientes;
        private ToolStripMenuItem btnMenuAlquileres;
        private ToolStripMenuItem btnSalir;
    }
}
