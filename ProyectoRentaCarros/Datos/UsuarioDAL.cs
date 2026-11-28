using System.Data;
using Microsoft.Data.SqlClient;
using ProyectoRentaCarros.Conexion;
using ProyectoRentaCarros.Entidades;

namespace ProyectoRentaCarros.Datos
{
    /// <summary>
    /// Capa de acceso a datos para autenticación de usuarios (FrmLogin).
    /// </summary>
    public class UsuarioDAL
    {
        private readonly ConexionBD _conexionBD;

        public UsuarioDAL() : this(new ConexionBD())
        {
        }

        public UsuarioDAL(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD ?? throw new ArgumentNullException(nameof(conexionBD));
        }

        /// <summary>
        /// Valida las credenciales de acceso contra sp_ValidarUsuario.
        /// Retorna el objeto Usuario si es válido, o null si las credenciales son incorrectas.
        /// </summary>
        public Usuario? ValidarLogin(string nombreUsuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(clave))
            {
                return null;
            }

            try
            {
                SqlConnection conexion = _conexionBD.AbrirConexion();
                using SqlCommand cmd = new("dbo.sp_ValidarUsuario", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@NombreUsuario", nombreUsuario.Trim());
                cmd.Parameters.AddWithValue("@Clave", clave);

                using SqlDataReader reader = cmd.ExecuteReader();
                if (!reader.Read())
                {
                    return null;
                }

                return new Usuario(
                    idUsuario: Convert.ToInt32(reader["IdUsuario"]),
                    nombreUsuario: reader["NombreUsuario"].ToString() ?? string.Empty,
                    clave: string.Empty,
                    rol: reader["Rol"].ToString() ?? string.Empty,
                    activo: Convert.ToBoolean(reader["Activo"])
                );
            }
            finally
            {
                _conexionBD.CerrarConexion();
            }
        }
    }
}
