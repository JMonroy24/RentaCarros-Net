using System.Data;
using Microsoft.Data.SqlClient;
using ProyectoRentaCarros.Conexion;
using ProyectoRentaCarros.Entidades;

namespace ProyectoRentaCarros.Datos
{
    /// <summary>
    /// Capa de acceso a datos para la entidad Vehiculo.
    /// Consume los procedimientos almacenados de la tabla VEHICULOS.
    /// </summary>
    public class VehiculoDAL
    {
        private readonly ConexionBD _conexionBD;

        public VehiculoDAL() : this(new ConexionBD())
        {
        }

        public VehiculoDAL(ConexionBD conexionBD)
        {
            _conexionBD = conexionBD ?? throw new ArgumentNullException(nameof(conexionBD));
        }

        /// <summary>
        /// Registra un nuevo vehículo mediante el procedimiento almacenado sp_RegistrarVehiculo.
        /// </summary>
        /// <returns>El IdVehiculo generado en la base de datos.</returns>
        public int Insertar(Vehiculo vehiculo)
        {
            ArgumentNullException.ThrowIfNull(vehiculo);

            try
            {
                SqlConnection conexion = _conexionBD.AbrirConexion();
                using SqlCommand cmd = new("dbo.sp_RegistrarVehiculo", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@Placa", vehiculo.Placa);
                cmd.Parameters.AddWithValue("@Marca", vehiculo.Marca);
                cmd.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
                cmd.Parameters.AddWithValue("@Anio", vehiculo.Anio);
                cmd.Parameters.AddWithValue("@PrecioDia", vehiculo.PrecioDia);
                cmd.Parameters.AddWithValue("@Estado", vehiculo.Estado);

                object? resultado = cmd.ExecuteScalar();
                return resultado != null ? Convert.ToInt32(resultado) : 0;
            }
            finally
            {
                _conexionBD.CerrarConexion();
            }
        }

        /// <summary>
        /// Lista todos los vehículos o los filtra por estado ('Disponible', 'Rentado').
        /// </summary>
        public List<Vehiculo> Listar(string? estado = null)
        {
            List<Vehiculo> lista = new();

            try
            {
                SqlConnection conexion = _conexionBD.AbrirConexion();
                using SqlCommand cmd = new("dbo.sp_ListarVehiculos", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@Estado", (object?)estado ?? DBNull.Value);

                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(MapearVehiculo(reader));
                }
            }
            finally
            {
                _conexionBD.CerrarConexion();
            }

            return lista;
        }

        /// <summary>
        /// Retorna únicamente los vehículos con estado 'Disponible' para cmbVehiculo en FrmAlquileres.
        /// </summary>
        public List<Vehiculo> ListarDisponibles() => Listar("Disponible");

        /// <summary>
        /// Obtiene un vehículo por su IdVehiculo (útil para cargar txtPrecioDia al seleccionar en cmbVehiculo).
        /// </summary>
        public Vehiculo? ObtenerPorId(int idVehiculo)
        {
            const string sql = @"
                SELECT IdVehiculo, Placa, Marca, Modelo, Anio, PrecioDia, Estado
                FROM dbo.VEHICULOS
                WHERE IdVehiculo = @IdVehiculo;";

            try
            {
                SqlConnection conexion = _conexionBD.AbrirConexion();
                using SqlCommand cmd = new(sql, conexion);
                cmd.Parameters.AddWithValue("@IdVehiculo", idVehiculo);

                using SqlDataReader reader = cmd.ExecuteReader();
                return reader.Read() ? MapearVehiculo(reader) : null;
            }
            finally
            {
                _conexionBD.CerrarConexion();
            }
        }

        /// <summary>
        /// Actualiza los datos o el estado de un vehículo mediante sp_ActualizarVehiculo.
        /// </summary>
        public bool Editar(Vehiculo vehiculo)
        {
            ArgumentNullException.ThrowIfNull(vehiculo);

            try
            {
                SqlConnection conexion = _conexionBD.AbrirConexion();
                using SqlCommand cmd = new("dbo.sp_ActualizarVehiculo", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@IdVehiculo", vehiculo.IdVehiculo);
                cmd.Parameters.AddWithValue("@Placa", vehiculo.Placa);
                cmd.Parameters.AddWithValue("@Marca", vehiculo.Marca);
                cmd.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
                cmd.Parameters.AddWithValue("@Anio", vehiculo.Anio);
                cmd.Parameters.AddWithValue("@PrecioDia", vehiculo.PrecioDia);
                cmd.Parameters.AddWithValue("@Estado", vehiculo.Estado);

                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                _conexionBD.CerrarConexion();
            }
        }

        /// <summary>
        /// Da de baja un vehículo mediante sp_EliminarVehiculo.
        /// </summary>
        public bool Eliminar(int idVehiculo)
        {
            try
            {
                SqlConnection conexion = _conexionBD.AbrirConexion();
                using SqlCommand cmd = new("dbo.sp_EliminarVehiculo", conexion)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@IdVehiculo", idVehiculo);

                return cmd.ExecuteNonQuery() > 0;
            }
            finally
            {
                _conexionBD.CerrarConexion();
            }
        }

        private static Vehiculo MapearVehiculo(SqlDataReader reader)
        {
            return new Vehiculo(
                idVehiculo: Convert.ToInt32(reader["IdVehiculo"]),
                placa: reader["Placa"].ToString() ?? string.Empty,
                marca: reader["Marca"].ToString() ?? string.Empty,
                modelo: reader["Modelo"].ToString() ?? string.Empty,
                anio: Convert.ToInt32(reader["Anio"]),
                precioDia: Convert.ToDecimal(reader["PrecioDia"]),
                estado: reader["Estado"].ToString() ?? string.Empty
            );
        }
    }
}
