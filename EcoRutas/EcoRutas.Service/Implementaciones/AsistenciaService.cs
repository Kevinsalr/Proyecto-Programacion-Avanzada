using System;
using System.Linq;
using EcoRutas.Data.Entities;
using EcoRutas.Repository.Interfaces;
using EcoRutas.Service.Exceptions;
using EcoRutas.Service.Interfaces;

namespace EcoRutas.Service.Implementaciones
{
    public class AsistenciaService : IAsistenciaService
    {
        private readonly IUnitOfWork _uow;
        public AsistenciaService(IUnitOfWork uow)
        {
            _uow = uow;
        }
        public void Registrar(int salidaId, string guiaId, string codigoPase, bool asistio)
        {
            var salida = ObtenerSalidaAbierta(salidaId, guiaId);

            if (DateTime.Now.Date < salida.FechaHora.Date)
                throw new ConflictoException("La asistencia solo puede ser resgitrada el dia de la salida");
            var pase = _uow.Pases.Consultar().FirstOrDefault(p =>
                p.Codigo == codigoPase && p.DetalleReserva.SalidaId == salidaId);

            if (pase == null)
                throw new NoEncontradoException("El pase no pertenece a esta salida");

            if (pase.Anulado)
                throw new ConflictoException("El pase esta anulado");
            pase.Asistio = asistio;
            _uow.Guardar();
        }

        public void CerrarLista(int salidaId, string guiaId)
        {
            var salida = ObtenerSalidaAbierta(salidaId, guiaId);
            if (salida.FechaHora > DateTime.Now)
                throw new ConflictoException("No se puede cerrar la lista antes de la hora de salida");

            var conAsistencia = _uow.Pases.Consultar()
                .Where(p => p.DetalleReserva.SalidaId == salidaId && p.Asistio && !p.Anulado)
                .Select(p => p.DetalleReservaId)
                .ToList();

            var detalles = _uow.DetallesReserva.Consultar()
                .Where(d => d.SalidaId == salidaId && d.Estado == EstadoDetalle.Confirmada)
                .ToList();

            foreach (var detalle in detalles)
            {
                detalle.Estado = conAsistencia.Contains(detalle.Id)
                    ? EstadoDetalle.Completada
                    : EstadoDetalle.NoPresentada;
            }
            salida.ListaCerrada = true;
            _uow.Guardar();
        }
        private Salida ObtenerSalidaAbierta(int salidaId, string guiaId)
        {
            var salida = _uow.Salidas.ObtenerPorId(salidaId);
            if (salida == null)
                throw new NoEncontradoException("La salida no existe");

            if (salida.GuiaId != guiaId)
                throw new AccesoDenegadoException("Esta salida no está asignada a usted");

            if (salida.ListaCerrada)
                throw new ConflictoException("La lista de esta salida ya fue cerrada");
            return salida;
        }
    }
}