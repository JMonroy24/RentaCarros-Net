using System.Data;
using MySql.Data.MySqlClient;

namespace ProyectoRentaCarros.Conexion
{
    /// <summary>
    /// Clase encargada únicamente de administrar la apertura y el cierre
    /// de la conexión hacia la base de datos MySQL/MariaDB mediante ADO.NET.
    /// </summary>
    public class ConexionBD
    {
        private readonly string _cadenaConexion;
        private MySqlConnection? _conexion;

        /// <summary>
        /// Inicializa la conexión con la cadena por defecto para XAMPP local.
        /// </summary>
        public ConexionBD()
            : this("Server=localhost;Port=3306;Database=RentaCarrosDB;Uid=root;Pwd=;")
        {
        }

        /// <summary>
        /// Inicializa la conexión con una cadena de conexión personalizada.
        /// </summary>
        /// <param name="cadenaConexion">Cadena de conexión a MySQL/MariaDB.</param>
        public ConexionBD(string cadenaConexion)
        {
            if (string.IsNullOrWhiteSpace(cadenaConexion))
            {
                throw new ArgumentException("La cadena de conexión no puede estar vacía.", nameof(cadenaConexion));
            }

            _cadenaConexion = cadenaConexion;
        }

        /// <summary>
        /// Abre y retorna una conexión activa hacia MySQL/MariaDB.
        /// </summary>
        public MySqlConnection AbrirConexion()
        {
            if (_conexion == null)
            {
                _conexion = new MySqlConnection(_cadenaConexion);
            }

            if (_conexion.State == ConnectionState.Closed || _conexion.State == ConnectionState.Broken)
            {
                _conexion.Open();
            }

            return _conexion;
        }

        /// <summary>
        /// Cierra la conexión actual si se encuentra abierta.
        /// </summary>
        public void CerrarConexion()
        {
            if (_conexion != null && _conexion.State != ConnectionState.Closed)
            {
                _conexion.Close();
            }
        }
    }
}
