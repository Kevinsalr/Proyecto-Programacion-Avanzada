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
        private const int MesesIngresos = 6;
        private const int MaxSalidas = 5;

        private readonly IUnitOfWork _uow;

        public DashboardService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public DashboardDto ObtenerResumen()
        {
            var ahora = DateTime.Now;
            var desde = new DateTime(ahora.Year, ahora.Month, 1).AddMonths(1 - MesesIngresos);

            var proximas = _uow.Salidas.Consultar()
                .Where(s => s.Activa && s.FechaHora > ahora);

            var vigentes = _uow.DetallesReserva.Consultar()
                .Where(d => d.Estado != EstadoDetalle.Cancelada);

            var cupos = proximas.Sum(s => (int?)s.CupoMax) ?? 0;
            var libres = proximas.Sum(s => (int?)s.CuposDisponibles) ?? 0;

            var estados = _uow.DetallesReserva.Consultar()
                .GroupBy(d => d.Estado)
                .Select(g => new { Estado = g.Key, Cantidad = g.Count() })
                .ToList();

            var ingresos = vigentes
                .Where(d => d.Reserva.FechaCreacion >= desde)
                .GroupBy(d => new { d.Reserva.FechaCreacion.Year, d.Reserva.FechaCreacion.Month })
                .Select(g => new
                {
                    g.Key.Year,
                    g.Key.Month,
                    Total = g.Sum(d => d.PrecioXPersona * d.CantidadPasajeros)
                }).ToList();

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
                    .ToList(),
                ReservasPorEstado = estados
                    .Select(x => new DashboardEstadoDto
                    {
                        Estado = x.Estado.ToString(),
                        Cantidad = x.Cantidad
                    }).ToList(),
                IngresosPorMes = Enumerable.Range(0, MesesIngresos)
                    .Select(i => desde.AddMonths(i))
                    .Select(m => new DashboardMesDto
                    {
                        Mes = m.ToString("MM/yyyy"),
                        Total = ingresos
                            .Where(x => x.Year == m.Year && x.Month == m.Month)
                            .Sum(x => x.Total)
                    }).ToList(),
                ProximasSalidas = proximas
                    .OrderBy(s => s.FechaHora)
                    .Take(MaxSalidas)
                    .Select(s => new DashboardSalidaDto
                    {
                        Tour = s.Tour.Nombre,
                        FechaHora = s.FechaHora,
                        CupoMax = s.CupoMax,
                        CuposDisponibles = s.CuposDisponibles
                    }).ToList()
            };
        }
    }
}