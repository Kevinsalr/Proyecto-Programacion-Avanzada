using EcoRutas.Data.Context;
using EcoRutas.Data.Entities;
using EcoRutas.Repository.Implementaciones;
using EcoRutas.Service.Interfaces;
using Microsoft.AspNet.Identity;

namespace EcoRutas.Service.Implementaciones
{
    public class ServiceFactory
    {
        public ServiceFactory(EcoRutasContext contexto, UserManager<ApplicationUser> userManager)
        {
            var uow = new UnitOfWork(contexto);
            Tours = new TourService(uow);
            Salidas = new SalidaService(uow);
            Reservas = new ReservaService(uow);
            Catalogo = new CatalogoService(uow);
            Guia = new GuiaService(uow);
            Usuarios = new UsuarioService(uow, userManager);
            Dashboard = new DashboardService(uow);
            Resenas = new ResenaService(uow, new Repositorio<Resena>(contexto));
            Asistencia = new AsistenciaService(uow);
        }

        public ITourService Tours { get; }
        public ISalidaService Salidas { get; }
        public IReservaService Reservas { get; }
        public ICatalogoService Catalogo { get; }
        public IGuiaService Guia { get; }
        public IUsuarioService Usuarios { get; }
        public IDashboardService Dashboard { get; }
        public IResenaService Resenas { get; }
        public IAsistenciaService Asistencia { get; }
    }
}