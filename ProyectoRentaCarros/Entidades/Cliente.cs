using System.ComponentModel;

namespace ProyectoRentaCarros.Entidades
{
    /// <summary>
    /// Representa la entidad Cliente correspondiente a la tabla CLIENTES.
    /// </summary>
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string DUI { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Telefono { get; set; }
        public string Licencia { get; set; }

        /// <summary>
        /// Propiedad calculada útil para mostrar el nombre completo en ComboBox.
        /// Oculta en DataGridView automático.
        /// </summary>
        [Browsable(false)]
        public string NombreCompleto => $"{Nombres} {Apellidos}".Trim();

        /// <summary>
        /// Constructor por defecto.
        /// </summary>
        public Cliente()
        {
            DUI = string.Empty;
            Nombres = string.Empty;
            Apellidos = string.Empty;
            Telefono = string.Empty;
            Licencia = string.Empty;
        }

        /// <summary>
        /// Constructor para registrar un nuevo cliente (sin IdCliente).
        /// </summary>
        public Cliente(string dui, string nombres, string apellidos, string telefono, string licencia)
        {
            DUI = dui;
            Nombres = nombres;
            Apellidos = apellidos;
            Telefono = telefono;
            Licencia = licencia;
        }

        /// <summary>
        /// Constructor completo con identificador.
        /// </summary>
        public Cliente(int idCliente, string dui, string nombres, string apellidos, string telefono, string licencia)
            : this(dui, nombres, apellidos, telefono, licencia)
        {
            IdCliente = idCliente;
        }

        public override string ToString() => $"{NombreCompleto} ({DUI})";
    }
}
