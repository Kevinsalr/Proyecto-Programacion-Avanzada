using System;
using System.Linq;
using EcoRutas.Data.Entities;
using EcoRutas.Repository.Interfaces;
using EcoRutas.Service.DTOs;
using EcoRutas.Service.Interfaces;

namespace EcoRutas.Service.Implementaciones
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _uow;

        public DashboardService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public DashboardDto ObtenerResumen()
        {
            var ahora = DateTime.Now;

            var proximas = _uow.Salidas.Consultar()
                .Where(s => s.Activa && s.FechaHora > ahora);

            var vigentes = _uow.DetallesReserva.Consultar()
                .Where(d => d.Estado != EstadoDetalle.Cancelada);

            var cupos = proximas.Sum(s => (int?)s.CupoMax) ?? 0;
            var libres = proximas.Sum(s => (int?)s.CuposDisponibles) ?? 0;

            return new DashboardDto
            {
                ToursActivos = _uow.Tours.Consultar().Count(t => t.Activo),
                SalidasProximas = proximas.Count(),
                ReservasConfirmadas = vigentes.Count(d => d.Estado == EstadoDetalle.Confirmada),
                Ingresos = vigentes.Sum(d => (decimal?)(d.PrecioXPersona * d.CantidadPasajeros)) ?? 0,
                OcupacionPorcentaje = cupos == 0
                    ? 0
                    : Math.Round((cupos - libres) * 100m / cupos, 1),
                PasajerosPorTour = vigentes
                    .GroupBy(d => d.Salida.Tour.Nombre)
                    .Select(g => new DashboardTourDto
                    {
                        Tour = g.Key,
                        Pasajeros = g.Sum(d => d.CantidadPasajeros)
                    })
                    .OrderByDescending(x => x.Pasajeros)
                    .ToList()
            };
        }
    }
}