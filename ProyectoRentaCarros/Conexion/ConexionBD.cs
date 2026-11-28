using System.Data;
using Microsoft.Data.SqlClient;

namespace ProyectoRentaCarros.Conexion
{
    /// <summary>
    /// Clase encargada únicamente de administrar la apertura y el cierre
    /// de la conexión hacia la base de datos SQL Server mediante ADO.NET.
    /// </summary>
    public class ConexionBD
    {
        private readonly string _cadenaConexion;
        private SqlConnection? _conexion;

        /// <summary>
        /// Inicializa la conexión con la cadena por defecto para SQL Server.
        /// Reemplaza Server, User Id y Password con los datos de tu instancia.
        /// </summary>
        public ConexionBD()
            : this("Server=TU_SERVIDOR;Database=RentaCarrosDB;User Id=TU_USUARIO;Password=TU_CONTRASENA;TrustServerCertificate=True;")
        {
        }

        /// <summary>
        /// Inicializa la conexión con una cadena de conexión personalizada.
        /// </summary>
        /// <param name="cadenaConexion">Cadena de conexión a SQL Server.</param>
        public ConexionBD(string cadenaConexion)
        {
            if (string.IsNullOrWhiteSpace(cadenaConexion))
            {
                throw new ArgumentException("La cadena de conexión no puede estar vacía.", nameof(cadenaConexion));
            }

            _cadenaConexion = cadenaConexion;
        }

        /// <summary>
        /// Abre y retorna una conexión activa hacia SQL Server.
        /// </summary>
        public SqlConnection AbrirConexion()
        {
            if (_conexion == null)
            {
                _conexion = new SqlConnection(_cadenaConexion);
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
