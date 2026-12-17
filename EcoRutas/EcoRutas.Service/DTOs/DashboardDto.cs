using System.Collections.Generic;

namespace EcoRutas.Service.DTOs
{
    public class DashboardDto
    {
        public int ToursActivos { get; set; }
        public int SalidasProximas { get; set; }
        public int ReservasConfirmadas { get; set; }
        public decimal Ingresos { get; set; }
        public decimal OcupacionPorcentaje { get; set; }
        public IList<DashboardTourDto> PasajerosPorTour { get; set; }
    }

    public class DashboardTourDto
    {
        public string Tour { get; set; }
        public int Pasajeros { get; set; }
    }
}