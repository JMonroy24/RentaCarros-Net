namespace ProyectoRentaCarros.Entidades
{
    /// <summary>
    /// Representa la entidad Usuario para el inicio de sesión en FrmLogin.
    /// </summary>
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string Clave { get; set; }
        public string Rol { get; set; }
        public bool Activo { get; set; }

        public Usuario()
        {
            NombreUsuario = string.Empty;
            Clave = string.Empty;
            Rol = "Administrador";
            Activo = true;
        }

        public Usuario(string nombreUsuario, string clave, string rol = "Administrador", bool activo = true)
        {
            NombreUsuario = nombreUsuario;
            Clave = clave;
            Rol = rol;
            Activo = activo;
        }

        public Usuario(int idUsuario, string nombreUsuario, string clave, string rol, bool activo)
            : this(nombreUsuario, clave, rol, activo)
        {
            IdUsuario = idUsuario;
        }
    }
}
