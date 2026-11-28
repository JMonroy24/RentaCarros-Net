namespace ProyectoRentaCarros.Entidades
{
    /// <summary>
    /// Representa la entidad Alquiler correspondiente a la tabla ALQUILERES.
    /// </summary>
    public class Alquiler
    {
        public int IdAlquiler { get; set; }
        public int IdCliente { get; set; }
        public int IdVehiculo { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public decimal TotalPagar { get; set; }

        // Propiedades informativas para consultas con JOIN (opcionales en formularios/reportes)
        public string? NombreCliente { get; set; }
        public string? DescripcionVehiculo { get; set; }

        /// <summary>
        /// Constructor por defecto.
        /// </summary>
        public Alquiler()
        {
            FechaInicio = DateTime.Today;
            FechaFin = DateTime.Today.AddDays(1);
        }

        /// <summary>
        /// Constructor para registrar un nuevo alquiler (sin IdAlquiler).
        /// </summary>
        public Alquiler(int idCliente, int idVehiculo, DateTime fechaInicio, DateTime fechaFin, decimal totalPagar)
        {
            IdCliente = idCliente;
            IdVehiculo = idVehiculo;
            FechaInicio = fechaInicio;
            FechaFin = fechaFin;
            TotalPagar = totalPagar;
        }

        /// <summary>
        /// Constructor completo con identificador.
        /// </summary>
        public Alquiler(int idAlquiler, int idCliente, int idVehiculo, DateTime fechaInicio, DateTime fechaFin, decimal totalPagar)
            : this(idCliente, idVehiculo, fechaInicio, fechaFin, totalPagar)
        {
            IdAlquiler = idAlquiler;
        }

        /// <summary>
        /// Calcula y asigna el TotalPagar según la cantidad de días y el precio diario del vehículo.
        /// Si las fechas son iguales, se cobra al menos 1 día.
        /// </summary>
        public decimal CalcularTotal(decimal precioDia)
        {
            TotalPagar = CalcularTotal(FechaInicio, FechaFin, precioDia);
            return TotalPagar;
        }

        /// <summary>
        /// Método estático útil para el botón btnCalcular en FrmAlquileres antes de instanciar Alquiler.
        /// </summary>
        public static decimal CalcularTotal(DateTime fechaInicio, DateTime fechaFin, decimal precioDia)
        {
            if (fechaFin.Date < fechaInicio.Date)
            {
                throw new InvalidOperationException("La fecha de fin no puede ser menor a la fecha de inicio.");
            }

            if (precioDia <= 0)
            {
                throw new ArgumentException("El precio por día debe ser mayor a cero.", nameof(precioDia));
            }

            int dias = (fechaFin.Date - fechaInicio.Date).Days;
            if (dias == 0)
            {
                dias = 1;
            }

            return dias * precioDia;
        }
    }
}
