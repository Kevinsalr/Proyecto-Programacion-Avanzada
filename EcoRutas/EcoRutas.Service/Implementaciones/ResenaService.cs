using System.Collections.Generic;
using System.Linq;
using EcoRutas.Data.Entities;
using EcoRutas.Repository.Interfaces;
using EcoRutas.Service.DTOs;
using EcoRutas.Service.Exceptions;
using EcoRutas.Service.Interfaces;

namespace EcoRutas.Service.Implementaciones
{
    public class ResenaService : IResenaService
    {
        private readonly IUnitOfWork _uow;
        private readonly IRepositorio<Resena> _resenas;

        public ResenaService(IUnitOfWork uow, IRepositorio<Resena> resenas)
        {
            _uow = uow;
            _resenas = resenas;
        }

        public IList<ResenaDto> ListarPendientes()
        {
            return _resenas.Consultar()
                .Where(r => r.Estado == "Pendiente")
                .OrderBy(r => r.FechaCreacion)
                .Select(r => new ResenaDto
                {
                    Id = r.ResenaId,
                    Tour = r.Tour.Nombre,
                    Asociado = r.Asociado.NombreCompleto,
                    Calificacion = r.Calificacion,
                    Comentario = r.Comentario,
                    Fecha = r.FechaCreacion
                }).ToList();
        }

        public void Moderar(int resenaId, string estado)
        {
            if (estado != "Aprobada" && estado != "Rechazada")
                throw new ValidacionException("El estado debe ser Aprobada o Rechazada.");

            var resena = _resenas.ObtenerPorId(resenaId);

            if (resena == null)
                throw new NoEncontradoException("La reseña no existe.");

            if (resena.Estado != "Pendiente")
                throw new ConflictoException("La reseña ya fue moderada.");

            resena.Estado = estado;
            _uow.Guardar();
        }
    }
}