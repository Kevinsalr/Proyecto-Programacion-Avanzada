using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using EcoRutas.Data.Context;
using EcoRutas.Data.Entities;

namespace EcoRutas.Data.Seed
{
    // Datos iniciales del catálogo: tours con 3 imágenes y salidas pasadas, del día y futuras.
    // Las imágenes salen de los archivos embebidos en Seed/Imagenes (tour-001-1.jpg o .png, etc.).
    public static class CatalogoSeed
    {
        private const string RolGuia = "Guia";
        private const int ImagenesPorTour = 3;

        // Días respecto a la fecha en que se ejecuta el seed: dos pasadas, una del día y dos futuras.
        private static readonly int[] DiasSalidas = { -10, -2, 0, 5, 15 };

        public static void Sembrar(EcoRutasContext context)
        {
            var guias = ObtenerGuias(context);
            if (guias.Count == 0) return;   // sin guías no se pueden crear salidas

            var guia1 = guias[0];
            var guia2 = guias.Count > 1 ? guias[1] : guias[0];

            CrearTour(context, new Tour
            {
                Codigo = "TOUR-001",
                Nombre = "Caminata al Volcán Arenal",
                Descripcion = "Recorrido por senderos entre bosque lluvioso y antiguas coladas de lava, " +
                    "con miradores hacia el volcán y la laguna de Arenal.",
                Categoria = "Caminata",
                Dificultad = "Moderada",
                DuracionMinutos = 180,
                PuntoEncuentro = "Entrada principal del Parque Nacional Volcán Arenal, La Fortuna",
                Activo = true
            }, 9, 45m, 12, guia1, guia2);

            CrearTour(context, new Tour
            {
                Codigo = "TOUR-002",
                Nombre = "Canopy en Monteverde",
                Descripcion = "Circuito de cables y puentes colgantes sobre el bosque nuboso, " +
                    "con equipo de seguridad completo y guías certificados.",
                Categoria = "Canopy",
                Dificultad = "Moderada",
                DuracionMinutos = 120,
                PuntoEncuentro = "Recepción de la Reserva Santa Elena, Monteverde",
                Activo = true
            }, 15, 60m, 10, guia2, guia1);

            CrearTour(context, new Tour
            {
                Codigo = "TOUR-003",
                Nombre = "Aves del Parque Nacional Carara",
                Descripcion = "Caminata temprano en la mañana con binoculares para observar lapas rojas, " +
                    "tucanes y aves migratorias en la transición entre bosque seco y húmedo.",
                Categoria = "Avistamiento de aves",
                Dificultad = "Fácil",
                DuracionMinutos = 150,
                PuntoEncuentro = "Puesto de ingreso del Parque Nacional Carara, Tárcoles",
                Activo = true
            }, 6, 35m, 8, guia1, guia2);

            CrearTour(context, new Tour
            {
                Codigo = "TOUR-004",
                Nombre = "Rafting en el río Pacuare",
                Descripcion = "Descenso por rápidos clase III y IV entre cañones y cataratas, " +
                    "con almuerzo típico en la ribera del río.",
                Categoria = "Rafting",
                Dificultad = "Difícil",
                DuracionMinutos = 300,
                PuntoEncuentro = "Punto de embarque en Tres Equis, Turrialba",
                Activo = true
            }, 7, 95m, 14, guia2, guia1);

            context.SaveChanges();
        }

        // ---------- Auxiliares ----------

        private static IList<string> ObtenerGuias(EcoRutasContext context)
        {
            var rolId = context.Roles
                .Where(r => r.Name == RolGuia)
                .Select(r => r.Id)
                .FirstOrDefault();

            return context.Users
                .Where(u => u.Activo && u.Roles.Any(r => r.RoleId == rolId))
                .OrderBy(u => u.Email)
                .Select(u => u.Id)
                .ToList();
        }

        // Si el tour ya existe solo se actualizan sus imágenes; si no, se crea con imágenes y salidas.
        private static void CrearTour(EcoRutasContext context, Tour tour, int hora,
            decimal precio, int cupoMax, string guiaA, string guiaB)
        {
            var existente = context.Tours.FirstOrDefault(t => t.Codigo == tour.Codigo);
            if (existente != null)
            {
                ActualizarImagenes(context, existente);
                return;
            }

            foreach (var imagen in LeerImagenes(tour.Codigo))
                tour.Imagenes.Add(imagen);

            var hoy = DateTime.Today;
            for (var i = 0; i < DiasSalidas.Length; i++)
            {
                tour.Salidas.Add(new Salida
                {
                    FechaHora = hoy.AddDays(DiasSalidas[i]).AddHours(hora),
                    GuiaId = i % 2 == 0 ? guiaA : guiaB,
                    PrecioXPersona = precio,
                    CupoMax = cupoMax,
                    CuposDisponibles = cupoMax,
                    Activa = true,
                    ListaCerrada = false
                });
            }

            context.Tours.Add(tour);
        }

        // Cambia las imágenes de un tour ya sembrado por las embebidas (solo si son distintas).
        private static void ActualizarImagenes(EcoRutasContext context, Tour tour)
        {
            var nuevas = LeerImagenes(tour.Codigo);
            if (nuevas.Count == 0) return;   // no hay archivos embebidos: no se toca nada

            var actuales = context.Imagenes
                .Where(i => i.TourId == tour.Id)
                .OrderBy(i => i.Orden)
                .ToList();

            var iguales = actuales.Count == nuevas.Count &&
                actuales.Zip(nuevas, (a, n) =>
                    a.NombreArchivo == n.NombreArchivo &&
                    a.Contenido.Length == n.Contenido.Length).All(x => x);
            if (iguales) return;

            context.Imagenes.RemoveRange(actuales);
            foreach (var imagen in nuevas)
            {
                imagen.TourId = tour.Id;
                context.Imagenes.Add(imagen);
            }
        }

        // Lee tour-00X-1/2/3 (.jpg o .png) desde los recursos embebidos del proyecto.
        private static List<Imagen> LeerImagenes(string codigoTour)
        {
            var lista = new List<Imagen>();
            var ensamblado = typeof(CatalogoSeed).Assembly;
            var recursos = ensamblado.GetManifestResourceNames();

            for (var i = 1; i <= ImagenesPorTour; i++)
            {
                foreach (var ext in new[] { "jpg", "png" })
                {
                    var nombre = codigoTour.ToLower() + "-" + i + "." + ext;
                    var recurso = recursos.FirstOrDefault(n =>
                        n.EndsWith("." + nombre, StringComparison.OrdinalIgnoreCase));
                    if (recurso == null) continue;

                    using (var flujo = ensamblado.GetManifestResourceStream(recurso))
                    using (var memoria = new MemoryStream())
                    {
                        flujo.CopyTo(memoria);
                        lista.Add(new Imagen
                        {
                            NombreArchivo = nombre,
                            TipoContenido = ext == "png" ? "image/png" : "image/jpeg",
                            Contenido = memoria.ToArray(),
                            Orden = i
                        });
                    }
                    break;
                }
            }
            return lista;
        }
    }
}