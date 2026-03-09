using MSM_EnvasadoAPI.Models.Smile;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Mappers.Smile
{
    public class MapperSmile
    {
        public static List<SolicitudMision_DTO> MapearTablaListaDTOSmile(DataTable dt)
        {
            return dt.AsEnumerable().Select(row =>
                new SolicitudMision_DTO
                {
                    IdSolicitudMision = row.Table.Columns.Contains("IdSolicitudMision") && !row.IsNull("IdSolicitudMision") ? row.Field<long>("IdSolicitudMision") : 0,
                    IdTipoSolicitud = row.Table.Columns.Contains("IdTipoSolicitud") && !row.IsNull("IdTipoSolicitud") ? row.Field<int>("IdTipoSolicitud") : 0,
                    TipoSolicitudDesc = row.Table.Columns.Contains("TipoSolicitudDesc") && !row.IsNull("TipoSolicitudDesc") ? row.Field<string>("TipoSolicitudDesc") : string.Empty,
                    IdEstadoSolicitud = row.Table.Columns.Contains("IdEstadoSolicitud") && !row.IsNull("IdEstadoSolicitud") ? row.Field<int>("IdEstadoSolicitud") : 0,
                    EstadoSolicitudDesc = row.Table.Columns.Contains("EstadoSolicitudDesc") && !row.IsNull("EstadoSolicitudDesc") ? row.Field<string>("EstadoSolicitudDesc") : string.Empty,
                    Fuente = row.Table.Columns.Contains("Fuente") && !row.IsNull("Fuente") ? row.Field<string>("Fuente") : string.Empty,
                    Destino = row.Table.Columns.Contains("Destino") && !row.IsNull("Destino") ? row.Field<string>("Destino") : string.Empty,
                    Equipo = row.Table.Columns.Contains("Equipo") && !row.IsNull("Equipo") ? row.Field<string>("Equipo") : string.Empty,
                    NombreEquipo = row.Table.Columns.Contains("NombreEquipo") && !row.IsNull("NombreEquipo") ? row.Field<string>("NombreEquipo") : string.Empty,
                    Prioridad = row.Table.Columns.Contains("Prioridad") && !row.IsNull("Prioridad") ? row.Field<int>("Prioridad") : 0,
                    SSCC = row.Table.Columns.Contains("SSCC") && !row.IsNull("SSCC") ? row.Field<string>("SSCC") : string.Empty,
                    IdMaterial = row.Table.Columns.Contains("IdMaterial") && !row.IsNull("IdMaterial") ? row.Field<string>("IdMaterial") : string.Empty,
                    DescripcionMaterial = row.Table.Columns.Contains("DescripcionMaterial") && !row.IsNull("DescripcionMaterial") ? row.Field<string>("DescripcionMaterial") : string.Empty,                    
                    EAN = row.Table.Columns.Contains("EAN") && !row.IsNull("EAN") ? row.Field<string>("EAN") : string.Empty,
                    Cantidad = row.Table.Columns.Contains("Cantidad") && !row.IsNull("Cantidad") ? row.Field<int>("Cantidad") : 0,
                    CantidadRecibida = row.Table.Columns.Contains("CantidadRecibida") && !row.IsNull("CantidadRecibida") ? row.Field<int>("CantidadRecibida") : 0,
                    EstadoCalidad = row.Table.Columns.Contains("EstadoCalidad") && !row.IsNull("EstadoCalidad") ? row.Field<string>("EstadoCalidad") : string.Empty,
                    NotasCambioCalidad = row.Table.Columns.Contains("NotasCambioCalidad") && !row.IsNull("NotasCambioCalidad") ? row.Field<string>("NotasCambioCalidad") : string.Empty,
                    IdEstadoSolicitudPrevio = row.Table.Columns.Contains("IdEstadoSolicitudPrevio") && !row.IsNull("IdEstadoSolicitudPrevio") ? row.Field<int>("IdEstadoSolicitudPrevio") : 0,
                    Error = row.Table.Columns.Contains("Error") && !row.IsNull("Error") ? row.Field<string>("Error") : string.Empty,
                    Creado = row.Table.Columns.Contains("Creado") && !row.IsNull("Creado") ? row.Field<DateTime>("Creado").ToLocalTime() : DateTime.Now,
                    CreadoPor = row.Table.Columns.Contains("CreadoPor") && !row.IsNull("CreadoPor") ? row.Field<string>("CreadoPor") : string.Empty,
                    Actualizado = row.Table.Columns.Contains("Actualizado") && !row.IsNull("Actualizado") ? row.Field<DateTime>("Actualizado").ToLocalTime() : DateTime.Now,
                    ActualizadoPor = row.Table.Columns.Contains("ActualizadoPor") && !row.IsNull("ActualizadoPor") ? row.Field<string>("ActualizadoPor") : string.Empty,
                }).ToList();
        }

        public static List<SolicitudMisionCompletada_DTO> MapearTablaListaDTOCompletadosSmile(DataTable dt)
        {
            return dt.AsEnumerable().Select(row =>
                new SolicitudMisionCompletada_DTO
                {
                    IdSolicitudMisionCompletada = row.Table.Columns.Contains("IdSolicitudMisionCompletada") && !row.IsNull("IdSolicitudMisionCompletada") ? row.Field<int>("IdSolicitudMisionCompletada") : 0,
                    IdSolicitudMision = row.Table.Columns.Contains("IdSolicitudMision") && !row.IsNull("IdSolicitudMision") ? row.Field<long>("IdSolicitudMision") : 0,
                    UnidadesRepuestas = row.Table.Columns.Contains("UnidadesRepuestas") && !row.IsNull("UnidadesRepuestas") ? row.Field<int?>("UnidadesRepuestas") : null,
                    UnidadesSolicitadas = row.Table.Columns.Contains("UnidadesSolicitadas") && !row.IsNull("UnidadesSolicitadas") ? row.Field<int?>("UnidadesSolicitadas") : null,
                    SSCC = row.Table.Columns.Contains("SSCC") && !row.IsNull("SSCC") ? row.Field<string>("SSCC") : string.Empty,
                    IdMaterial = row.Table.Columns.Contains("IdMaterial") && !row.IsNull("IdMaterial") ? row.Field<string>("IdMaterial") : string.Empty,
                    EAN = row.Table.Columns.Contains("EAN") && !row.IsNull("EAN") ? row.Field<string>("EAN") : string.Empty,
                    Proveedor = row.Table.Columns.Contains("Proveedor") && !row.IsNull("Proveedor") ? row.Field<string>("Proveedor") : string.Empty,
                    Lote = row.Table.Columns.Contains("Lote") && !row.IsNull("Lote") ? row.Field<string>("Lote") : string.Empty,
                    Cantidad = row.Table.Columns.Contains("Cantidad") && !row.IsNull("Cantidad") ? row.Field<int?>("Cantidad") : null,
                    EstadoCalidad = row.Table.Columns.Contains("EstadoCalidad") && !row.IsNull("EstadoCalidad") ? row.Field<string>("EstadoCalidad") : string.Empty,
                    FechaProduccion = row.Table.Columns.Contains("FechaProduccion") && !row.IsNull("FechaProduccion") ? row.Field<DateTime?>("FechaProduccion") : null,
                    FechaCaducidad = row.Table.Columns.Contains("FechaCaducidad") && !row.IsNull("FechaCaducidad") ? row.Field<DateTime?>("FechaCaducidad") : null,
                    Creado = row.Table.Columns.Contains("Creado") && !row.IsNull("Creado") ? row.Field<DateTime>("Creado").ToLocalTime() : (DateTime?)null,
                    CreadoPor = row.Table.Columns.Contains("CreadoPor") && !row.IsNull("CreadoPor") ? row.Field<string>("CreadoPor") : string.Empty,
                    Actualizado = row.Table.Columns.Contains("Actualizado") && !row.IsNull("Actualizado") ? row.Field<DateTime>("Actualizado").ToLocalTime() : (DateTime?)null,
                    ActualizadoPor = row.Table.Columns.Contains("ActualizadoPor") && !row.IsNull("ActualizadoPor") ? row.Field<string>("ActualizadoPor") : string.Empty,
                }).ToList();
        }

        public static List<StockSmile_DTO> MapearTablaListaDTOStockSmile(DataTable dt) =>
            dt.AsEnumerable().Select(row => new StockSmile_DTO
            {
                IdMaterial = row.Table.Columns.Contains("IdMaterial") && !row.IsNull("IdMaterial") ? row.Field<string>("IdMaterial") : string.Empty,
                DescripcionMaterial = row.Table.Columns.Contains("DescripcionMaterial") && !row.IsNull("DescripcionMaterial") ? row.Field<string>("DescripcionMaterial") : string.Empty,
                IdClaseMaterial = row.Table.Columns.Contains("IdClaseMaterial") && !row.IsNull("IdClaseMaterial") ? row.Field<string>("IdClaseMaterial") : string.Empty,
                IdSubClaseMaterial = row.Table.Columns.Contains("IdSubClaseMaterial") && !row.IsNull("IdSubClaseMaterial") ? row.Field<string>("IdSubClaseMaterial") : string.Empty,
                IdProveedor = row.Table.Columns.Contains("IdProveedor") && !row.IsNull("IdProveedor") ? row.Field<int>("IdProveedor") : 0,
                DescripcionProveedor = row.Table.Columns.Contains("DescripcionProveedor") && !row.IsNull("DescripcionProveedor") ? row.Field<string>("DescripcionProveedor") : string.Empty,
                IdStock = row.Table.Columns.Contains("IdStock") && !row.IsNull("IdStock") ? row.Field<int>("IdStock") : 0,
                PaletsDisponibles = row.Table.Columns.Contains("PaletsDisponibles") && !row.IsNull("PaletsDisponibles") ? row.Field<int?>("PaletsDisponibles") : 0,
                UnidadesDisponibles = row.Table.Columns.Contains("UnidadesDisponibles") && !row.IsNull("UnidadesDisponibles") ? row.Field<int?>("UnidadesDisponibles") : 0,
                UnidadesSolicitadas = row.Table.Columns.Contains("UnidadesSolicitadas") && !row.IsNull("UnidadesSolicitadas") ? row.Field<int?>("UnidadesSolicitadas") : 0,
                CalculoPalets = row.Table.Columns.Contains("CalculoPalets") && !row.IsNull("CalculoPalets") ? row.Field<string>("CalculoPalets") : string.Empty,
                EAN = row.Table.Columns.Contains("EAN") && !row.IsNull("EAN") ? row.Field<string>("EAN") : string.Empty,
                Lote = row.Table.Columns.Contains("Lote") && !row.IsNull("Lote") ? row.Field<string>("Lote") : string.Empty,
                Fecha = row.Table.Columns.Contains("Fecha") && !row.IsNull("Fecha") ? row.Field<DateTime?>("Fecha") : null,
                Creado = row.Table.Columns.Contains("Creado") && !row.IsNull("Creado") ? row.Field<DateTime>("Creado").ToLocalTime() : (DateTime?)null,
                CreadoPor = row.Table.Columns.Contains("CreadoPor") && !row.IsNull("CreadoPor") ? row.Field<string>("CreadoPor") : string.Empty,
                Actualizado = row.Table.Columns.Contains("Actualizado") && !row.IsNull("Actualizado") ? row.Field<DateTime>("Actualizado").ToLocalTime() : (DateTime?)null,
                ActualizadoPor = row.Table.Columns.Contains("ActualizadoPor") && !row.IsNull("ActualizadoPor") ? row.Field<string>("ActualizadoPor") : string.Empty,
            }).ToList();

        public static List<MaestroClaseSubClaseMMPPUbicacion_DTO> MapearTablaListaDTOMaestroClaseSubClaseMMPPUbicacion(DataTable dt)
        {
            return dt.AsEnumerable().Select(row => new MaestroClaseSubClaseMMPPUbicacion_DTO
            {
                Id = row.Table.Columns.Contains("Id") && !row.IsNull("Id") ? row.Field<int>("Id") : 0,
                IdLinea = row.Table.Columns.Contains("IdLinea") && !row.IsNull("IdLinea") ? row.Field<string>("IdLinea") : string.Empty,
                IdZona = row.Table.Columns.Contains("IdZona") && !row.IsNull("IdZona") ? row.Field<string>("IdZona") : string.Empty,
                IdClaseMMPP = row.Table.Columns.Contains("IdClaseMMPP") && !row.IsNull("IdClaseMMPP") ? row.Field<string>("IdClaseMMPP") : string.Empty,
                IdSubClaseMMPP = row.Table.Columns.Contains("IdSubClaseMMPP") && !row.IsNull("IdSubClaseMMPP") ? row.Field<string>("IdSubClaseMMPP") : string.Empty,
                IdUbicacionPeticion = row.Table.Columns.Contains("IdUbicacionPeticion") && !row.IsNull("IdUbicacionPeticion") ? row.Field<int>("IdUbicacionPeticion") : 0,
                UbicacionPeticion = row.Table.Columns.Contains("UbicacionPeticion") && !row.IsNull("UbicacionPeticion") ? row.Field<string>("UbicacionPeticion") : string.Empty,
                NombreUbicacionPeticion = row.Table.Columns.Contains("NombreUbicacionPeticion") && !row.IsNull("NombreUbicacionPeticion") ? row.Field<string>("NombreUbicacionPeticion") : string.Empty,
                IdZonaUbicacionPeticion = row.Table.Columns.Contains("IdZonaUbicacionPeticion") && !row.IsNull("IdZonaUbicacionPeticion") ? row.Field<string>("IdZonaUbicacionPeticion") : string.Empty,
                IdLineaPeticion = row.Table.Columns.Contains("IdLineaPeticion") && !row.IsNull("IdLineaPeticion") ? row["IdLineaPeticion"].ToString() : string.Empty,
                IdUbicacionCreacionLote = row.Table.Columns.Contains("IdUbicacionCreacionLote") && !row.IsNull("IdUbicacionCreacionLote") ? row.Field<int>("IdUbicacionCreacionLote") : 0,
                UbicacionCreacion = row.Table.Columns.Contains("UbicacionCreacion") && !row.IsNull("UbicacionCreacion") ? row.Field<string>("UbicacionCreacion") : string.Empty,
                NombreUbicacionCreacion = row.Table.Columns.Contains("NombreUbicacionCreacion") && !row.IsNull("NombreUbicacionCreacion") ? row.Field<string>("NombreUbicacionCreacion") : string.Empty,
                IdLineaCreacion = row.Table.Columns.Contains("IdLineaCreacion") && !row.IsNull("IdLineaCreacion") ? row["IdLineaCreacion"].ToString() : string.Empty,
                IdUbicacionDevolucion = row.Table.Columns.Contains("IdUbicacionDevolucion") && !row.IsNull("IdUbicacionDevolucion") ? row.Field<int>("IdUbicacionDevolucion") : 0,
                UbicacionDevolucion = row.Table.Columns.Contains("UbicacionDevolucion") && !row.IsNull("UbicacionDevolucion") ? row.Field<string>("UbicacionDevolucion") : string.Empty,
                NombreUbicacionDevolucion = row.Table.Columns.Contains("NombreUbicacionDevolucion") && !row.IsNull("NombreUbicacionDevolucion") ? row.Field<string>("NombreUbicacionDevolucion") : string.Empty,
                IdLineaDevolucion = row.Table.Columns.Contains("IdLineaDevolucion") && !row.IsNull("IdLineaDevolucion") ? row["IdLineaDevolucion"].ToString() : string.Empty,
                Creado = row.Table.Columns.Contains("Creado") && !row.IsNull("Creado") ? row.Field<DateTime>("Creado").ToLocalTime() : DateTime.Now,
                CreadoPor = row.Table.Columns.Contains("CreadoPor") && !row.IsNull("CreadoPor") ? row.Field<string>("CreadoPor") : string.Empty,
                Actualizado = row.Table.Columns.Contains("Actualizado") && !row.IsNull("Actualizado") ? row.Field<string>("Actualizado") : string.Empty,
                ActualizadoPor = row.Table.Columns.Contains("ActualizadoPor") && !row.IsNull("ActualizadoPor") ? row.Field<string>("ActualizadoPor") : string.Empty,
            }).ToList();
        }

    }

}
