using System;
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
        public IList<DashboardEstadoDto> ReservasPorEstado { get; set; }
        public IList<DashboardMesDto> IngresosPorMes { get; set; }
        public IList<DashboardSalidaDto> ProximasSalidas { get; set; }
    }

    public class DashboardTourDto
    {
        public string Tour { get; set; }
        public int Pasajeros { get; set; }
    }

    public class DashboardEstadoDto
    {
        public string Estado { get; set; }
        public int Cantidad { get; set; }
    }

    public class DashboardMesDto
    {
        public string Mes { get; set; }
        public decimal Total { get; set; }
    }

    public class DashboardSalidaDto
    {
        public string Tour { get; set; }
        public DateTime FechaHora { get; set; }
        public int CupoMax { get; set; }
        public int CuposDisponibles { get; set; }
    }
}