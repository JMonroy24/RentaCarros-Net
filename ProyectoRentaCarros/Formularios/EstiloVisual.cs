using System.Drawing.Drawing2D;

namespace ProyectoRentaCarros.Formularios
{
    // Los bitmaps se crean después de InitializeComponent; el diseñador solo usa controles estándar.
    internal static class EstiloVisual
    {
        internal static bool EnDisenador(Control control) =>
            System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime
            || control.Site?.DesignMode == true;

        internal static void AsignarIconos(Control contenedor)
        {
            foreach (Control control in contenedor.Controls)
            {
                if (control is Button boton)
                {
                    Bitmap imagen = DibujarIcono(boton.Name, Color.White);
                    boton.Image = imagen;
                    boton.ImageAlign = ContentAlignment.MiddleLeft;
                    boton.TextImageRelation = TextImageRelation.ImageBeforeText;
                    boton.Disposed += (_, _) => imagen.Dispose();
                }
                if (control is ToolStrip barra && control is not MenuStrip && control is not StatusStrip)
                {
                    foreach (ToolStripItem elemento in barra.Items)
                    {
                        if (elemento is not ToolStripButton) continue;
                        Bitmap imagen = DibujarIcono(elemento.Name ?? string.Empty, Color.FromArgb(28, 53, 82));
                        elemento.Image = imagen;
                        elemento.Disposed += (_, _) => imagen.Dispose();
                    }
                }
                AsignarIconos(control);
            }
        }

        private static Bitmap DibujarIcono(string nombre, Color color)
        {
            Bitmap imagen = new(20, 20);
            using Graphics grafico = Graphics.FromImage(imagen);
            grafico.SmoothingMode = SmoothingMode.AntiAlias;
            using Pen trazo = new(color, 1.7f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            using SolidBrush relleno = new(color);
            string accion = nombre.Replace("btn", "").Replace("tool", "");
            switch (accion)
            {
                case "Eliminar":
                    grafico.DrawRectangle(trazo, 5, 6, 10, 11);
                    grafico.DrawLine(trazo, 3, 4, 17, 4);
                    grafico.DrawLine(trazo, 7, 2, 13, 2);
                    grafico.DrawLine(trazo, 8, 9, 8, 14);
                    grafico.DrawLine(trazo, 12, 9, 12, 14);
                    break;
                case "Actualizar":
                case "Devolver":
                    grafico.DrawArc(trazo, 3, 3, 14, 14, 35, 285);
                    grafico.DrawLines(trazo, new Point[] { new(11, 2), new(16, 3), new(15, 8) });
                    break;
                case "Limpiar":
                    grafico.DrawPolygon(trazo, new Point[] { new(3, 12), new(10, 3), new(17, 9), new(10, 17), new(7, 17) });
                    grafico.DrawLine(trazo, 6, 9, 13, 14);
                    break;
                case "Calcular":
                    grafico.DrawRectangle(trazo, 4, 2, 12, 16);
                    grafico.DrawRectangle(trazo, 6, 4, 8, 4);
                    for (int x = 6; x <= 12; x += 3)
                        for (int y = 11; y <= 15; y += 4) grafico.FillRectangle(relleno, x, y, 1.5f, 1.5f);
                    break;
                case "Clientes":
                    grafico.DrawEllipse(trazo, 7, 2, 6, 6);
                    grafico.DrawArc(trazo, 3, 10, 14, 13, 180, 180);
                    break;
                case "Vehiculos":
                    grafico.DrawRectangle(trazo, 2, 8, 16, 7);
                    grafico.DrawLines(trazo, new Point[] { new(4, 8), new(6, 3), new(14, 3), new(16, 8) });
                    grafico.FillEllipse(relleno, 4, 14, 3, 3);
                    grafico.FillEllipse(relleno, 13, 14, 3, 3);
                    break;
                case "Salir":
                case "Ingresar":
                    grafico.DrawLines(trazo, new Point[] { new(9, 3), new(3, 3), new(3, 17), new(9, 17) });
                    grafico.DrawLine(trazo, 7, 10, 18, 10);
                    grafico.DrawLines(trazo, new Point[] { new(14, 6), new(18, 10), new(14, 14) });
                    break;
                default:
                    grafico.DrawRectangle(trazo, 4, 2, 12, 16);
                    grafico.DrawLine(trazo, 7, 6, 13, 6);
                    grafico.DrawLine(trazo, 7, 10, 13, 10);
                    grafico.DrawLine(trazo, 7, 14, 11, 14);
                    break;
            }
            return imagen;
        }

        internal static void ConfigurarColumnas(DataGridView tabla)
        {
            foreach (DataGridViewColumn columna in tabla.Columns)
            {
                columna.MinimumWidth = 65;
                columna.FillWeight = 85;
                columna.HeaderText = columna.Name switch
                {
                    "IdCliente" or "IdVehiculo" or "IdAlquiler" => "ID",
                    "Anio" => "Año",
                    "PrecioDia" => "Precio / día",
                    "FechaInicio" => "Fecha inicio",
                    "FechaFin" => "Fecha fin",
                    "TotalPagar" => "Total a pagar",
                    "NombreCliente" => "Cliente",
                    "DescripcionVehiculo" => "Vehículo",
                    _ => columna.Name
                };
                if (columna.Name.StartsWith("Id")) columna.FillWeight = 40;
                if (columna.Name is "PrecioDia" or "TotalPagar")
                {
                    columna.DefaultCellStyle.Format = "N2";
                    columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (columna.Name is "FechaInicio" or "FechaFin") columna.DefaultCellStyle.Format = "dd/MM/yyyy";
                if (columna.Name is "NombreCliente" or "DescripcionVehiculo")
                {
                    columna.FillWeight = 190;
                    columna.MinimumWidth = 160;
                    columna.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                }
                if (tabla.Name == "dgvAlquileres" && columna.Name is "IdCliente" or "IdVehiculo") columna.Visible = false;
            }
        }
    }
}
