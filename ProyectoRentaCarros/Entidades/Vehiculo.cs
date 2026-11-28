using System.ComponentModel;

namespace ProyectoRentaCarros.Entidades
{
    /// <summary>
    /// Representa la entidad Vehículo correspondiente a la tabla VEHICULOS.
    /// </summary>
    public class Vehiculo
    {
        public int IdVehiculo { get; set; }
        public string Placa { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Anio { get; set; }
        public decimal PrecioDia { get; set; }
        public string Estado { get; set; }

        /// <summary>
        /// Propiedad calculada útil para mostrar el vehículo en ComboBox (DisplayMember = "DescripcionCompleta").
        /// Oculta en DataGridView automático.
        /// </summary>
        [Browsable(false)]
        public string DescripcionCompleta => $"{Marca} {Modelo} ({Anio}) - {Placa}";

        /// <summary>
        /// Constructor por defecto. Inicializa el estado como Disponible.
        /// </summary>
        public Vehiculo()
        {
            Placa = string.Empty;
            Marca = string.Empty;
            Modelo = string.Empty;
            Estado = "Disponible";
        }

        /// <summary>
        /// Constructor para registrar un nuevo vehículo (sin IdVehiculo).
        /// </summary>
        public Vehiculo(string placa, string marca, string modelo, int anio, decimal precioDia, string estado = "Disponible")
        {
            Placa = placa;
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
            PrecioDia = precioDia;
            Estado = estado;
        }

        /// <summary>
        /// Constructor completo con identificador.
        /// </summary>
        public Vehiculo(int idVehiculo, string placa, string marca, string modelo, int anio, decimal precioDia, string estado)
            : this(placa, marca, modelo, anio, precioDia, estado)
        {
            IdVehiculo = idVehiculo;
        }

        public override string ToString() => DescripcionCompleta;
    }
}
