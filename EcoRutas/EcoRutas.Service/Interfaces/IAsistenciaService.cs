namespace EcoRutas.Service.Interfaces
{
    public interface IAsistenciaService
    {
        void Registrar(int salidaId, string guiaId, string codigoPase, bool asistio);
        void CerrarLista(int salidaId, string guiaId);
    }
}