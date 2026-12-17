using System;

namespace EcoRutas.Service.DTOs
{
    public class ResenaDto
    {
        public int Id { get; set; }
        public string Tour { get; set; }
        public string Asociado { get; set; }
        public int Calificacion { get; set; }
        public string Comentario { get; set; }
        public DateTime Fecha { get; set; }
    }

    public class ModerarResenaDto
    {
        public string Estado { get; set; }
    }
}