using MySql.Data.MySqlClient;
using ProyectoRentaCarros.Conexion;
using ProyectoRentaCarros.Entidades;

namespace ProyectoRentaCarros.Datos
{
    /// <summary>
    /// Capa de acceso a datos para la entidad Cliente.
    /// Utiliza consultas SQL parametrizadas sobre la tabla CLIENTES.
    /// </summary>
    public class ClienteDAL
    {
        private readonly ConexionBD _conexionBD;

        public ClienteDAL() : this(new ConexionBD())
        {
        }

        public ClienteDAL(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD ?? throw new ArgumentNullException(nameof(conexionBD));
        }

        /// <summary>
        /// Inserta un nuevo cliente y retorna el IdCliente generado.
        /// </summary>
        public int Insertar(Cliente cliente)
        {
            ArgumentNullException.ThrowIfNull(cliente);

            const string sql = @"
                INSERT INTO CLIENTES (DUI, Nombres, Apellidos, Telefono, Licencia)
                VALUES (@DUI, @Nombres, @Apellidos, @Telefono, @Licencia);
                SELECT LAST_INSERT_ID();";

            try
            {
                MySqlConnection conexion = _conexionBD.AbrirConexion();
                using MySqlCommand cmd = new(sql, conexion);

                AgregarParametrosCliente(cmd, cliente);

                object? resultado = cmd.ExecuteScalar();
                return resultado != null ? Convert.ToInt32(resultado) : 0;
            }
            finally
            {
                _conexionBD.CerrarConexion();
            }
        }

        /// <summary>
        /// Obtiene la lista completa de clientes ordenados del más reciente al más antiguo.
        /// </summary>
        public List<Cliente> Listar()
        {
            const string sql = @"
                SELECT IdCliente, DUI, Nombres, Apellidos, Telefono, Licencia
                FROM CLIENTES
                ORDER BY IdCliente DESC;";

            List<Cliente> lista = new();

            try
            {
                MySqlConnection conexion = _conexionBD.AbrirConexion();
                using MySqlCommand cmd = new(sql, conexion);
                using MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(MapearCliente(reader));
                }
            }
            finally
            {
                _conexionBD.CerrarConexion();
            }

            return lista;
        }

        /// <summary>
        /// Busca un cliente por su identificador único.
        /// </summary>
        public Cliente? ObtenerPorId(int idCliente)
        {
            const string sql = @"
                SELECT IdCliente, DUI, Nombres, Apellidos, Telefono, Licencia
                FROM CLIENTES
                WHERE IdCliente = @IdCliente;";

            try
            {
                MySqlConnection conexion = _conexionBD.AbrirConexion();
                using MySqlCommand cmd = new(sql, conexion);
                cmd.Parameters.AddWithValue("@IdCliente", idCliente);

                using MySqlDataReader reader = cmd.ExecuteReader();
                return reader.Read() ? MapearCliente(reader) : null;
            }
            finally
            {
                _conexionBD.CerrarConexion();
            }
        }

        /// <summary>
        /// Actualiza los datos de un cliente existente.
        /// </summary>
        public bool Editar(Cliente cliente)
        {
            ArgumentNullException.ThrowIfNull(cliente);

            const string sql = @"
                UPDATE CLIENTES
                SET DUI       = @DUI,
                    Nombres   = @Nombres,
                    Apellidos = @Apellidos,
                    Telefono  = @Telefono,
                    Licencia  = @Licencia
                WHERE IdCliente = @IdCliente;";

            try
            {
                MySqlConnection conexion = _conexionBD.AbrirConexion();
                using MySqlCommand cmd = new(sql, conexion);

                cmd.Parameters.AddWithValue("@IdCliente", cliente.IdCliente);
                AgregarParametrosCliente(cmd, cliente);

                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                _conexionBD.CerrarConexion();
            }
        }

        /// <summary>
        /// Elimina un cliente por su IdCliente, validando antes que no tenga alquileres asociados.
        /// </summary>
        public bool Eliminar(int idCliente)
        {
            const string sqlVerificar = @"SELECT COUNT(1) FROM ALQUILERES WHERE IdCliente = @IdCliente;";
            const string sqlEliminar = @"DELETE FROM CLIENTES WHERE IdCliente = @IdCliente;";

            try
            {
                MySqlConnection conexion = _conexionBD.AbrirConexion();

                using (MySqlCommand cmdVerificar = new(sqlVerificar, conexion))
                {
                    cmdVerificar.Parameters.AddWithValue("@IdCliente", idCliente);
                    int alquileres = Convert.ToInt32(cmdVerificar.ExecuteScalar());
                    if (alquileres > 0)
                    {
                        throw new InvalidOperationException("No se puede eliminar el cliente porque tiene alquileres registrados.");
                    }
                }

                using MySqlCommand cmd = new(sqlEliminar, conexion);
                cmd.Parameters.AddWithValue("@IdCliente", idCliente);

                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                _conexionBD.CerrarConexion();
            }
        }

        private static void AgregarParametrosCliente(MySqlCommand cmd, Cliente cliente)
        {
            cmd.Parameters.AddWithValue("@DUI", cliente.DUI);
            cmd.Parameters.AddWithValue("@Nombres", cliente.Nombres);
            cmd.Parameters.AddWithValue("@Apellidos", cliente.Apellidos);
            cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono);
            cmd.Parameters.AddWithValue("@Licencia", cliente.Licencia);
        }

        private static Cliente MapearCliente(MySqlDataReader reader)
        {
            return new Cliente(
                idCliente: Convert.ToInt32(reader["IdCliente"]),
                dui: reader["DUI"].ToString() ?? string.Empty,
                nombres: reader["Nombres"].ToString() ?? string.Empty,
                apellidos: reader["Apellidos"].ToString() ?? string.Empty,
                telefono: reader["Telefono"].ToString() ?? string.Empty,
                licencia: reader["Licencia"].ToString() ?? string.Empty
            );
        }
    }
}
