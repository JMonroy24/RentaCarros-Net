using System.Data;
using MySql.Data.MySqlClient;
using ProyectoRentaCarros.Conexion;
using ProyectoRentaCarros.Entidades;

namespace ProyectoRentaCarros.Datos
{
    /// <summary>
    /// Capa de acceso a datos para la entidad Alquiler.
    /// Consume los procedimientos almacenados de la tabla ALQUILERES.
    /// </summary>
    public class AlquilerDAL
    {
        private readonly ConexionBD _conexionBD;

        public AlquilerDAL() : this(new ConexionBD())
        {
        }

        public AlquilerDAL(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD ?? throw new ArgumentNullException(nameof(conexionBD));
        }

        /// <summary>
        /// Registra un nuevo alquiler mediante sp_RegistrarAlquiler, el cual guarda
        /// la renta y actualiza automáticamente el estado del vehículo a 'Rentado'.
        /// </summary>
        /// <returns>El IdAlquiler generado en la base de datos.</returns>
        public int Insertar(Alquiler alquiler)
        {
            ArgumentNullException.ThrowIfNull(alquiler);

            if (alquiler.FechaFin.Date < alquiler.FechaInicio.Date)
            {
                throw new ArgumentException("La fecha de fin no puede ser menor a la fecha de inicio.");
            }

            try
            {
                MySqlConnection conexion = _conexionBD.AbrirConexion();
                using MySqlCommand cmd = new("sp_RegistrarAlquiler", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@p_IdCliente", alquiler.IdCliente);
                cmd.Parameters.AddWithValue("@p_IdVehiculo", alquiler.IdVehiculo);
                cmd.Parameters.AddWithValue("@p_FechaInicio", alquiler.FechaInicio.Date);
                cmd.Parameters.AddWithValue("@p_FechaFin", alquiler.FechaFin.Date);
                cmd.Parameters.AddWithValue("@p_TotalPagar", alquiler.TotalPagar);

                object? resultado = cmd.ExecuteScalar();
                return resultado != null ? Convert.ToInt32(resultado) : 0;
            }
            finally
            {
                _conexionBD.CerrarConexion();
            }
        }

        /// <summary>
        /// Lista todos los alquileres con la información del cliente y del vehículo.
        /// </summary>
        public List<Alquiler> Listar()
        {
            List<Alquiler> lista = new();

            try
            {
                MySqlConnection conexion = _conexionBD.AbrirConexion();
                using MySqlCommand cmd = new("sp_ListarAlquileres", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                using MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(MapearAlquiler(reader));
                }
            }
            finally
            {
                _conexionBD.CerrarConexion();
            }

            return lista;
        }

        /// <summary>
        /// Marca un vehículo como 'Disponible' al finalizar su alquiler.
        /// </summary>
        public bool DevolverVehiculo(int idVehiculo)
        {
            try
            {
                MySqlConnection conexion = _conexionBD.AbrirConexion();
                using MySqlCommand cmd = new("sp_DevolverVehiculo", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@p_IdVehiculo", idVehiculo);

                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                _conexionBD.CerrarConexion();
            }
        }

        /// <summary>
        /// Elimina un registro de alquiler por su IdAlquiler.
        /// </summary>
        public bool Eliminar(int idAlquiler)
        {
            const string sql = @"DELETE FROM ALQUILERES WHERE IdAlquiler = @p_IdAlquiler;";

            try
            {
                MySqlConnection conexion = _conexionBD.AbrirConexion();
                using MySqlCommand cmd = new(sql, conexion);
                cmd.Parameters.AddWithValue("@p_IdAlquiler", idAlquiler);

                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                _conexionBD.CerrarConexion();
            }
        }

        private static Alquiler MapearAlquiler(MySqlDataReader reader)
        {
            return new Alquiler(
                idAlquiler: Convert.ToInt32(reader["IdAlquiler"]),
                idCliente: Convert.ToInt32(reader["IdCliente"]),
                idVehiculo: Convert.ToInt32(reader["IdVehiculo"]),
                fechaInicio: Convert.ToDateTime(reader["FechaInicio"]),
                fechaFin: Convert.ToDateTime(reader["FechaFin"]),
                totalPagar: Convert.ToDecimal(reader["TotalPagar"])
            )
            {
                NombreCliente = reader["NombreCliente"].ToString(),
                DescripcionVehiculo = reader["DescripcionVehiculo"].ToString()
            };
        }
    }
}
