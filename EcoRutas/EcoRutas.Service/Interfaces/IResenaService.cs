using System.Collections.Generic;
using EcoRutas.Service.DTOs;

namespace EcoRutas.Service.Interfaces
{
    public interface IResenaService
    {
        IList<ResenaDto> ListarPendientes();
        void Moderar(int resenaId, string estado);
    }
}