using MSM_EnvasadoAPI.Models.General;
using MSM_EnvasadoAPI.Models.Planificador;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace MSM_EnvasadoAPI.Mappers.Planificador
{
    public class MapperPlanificador
    {
    
        public static List<WOPlanificadasJDE_DTO> MapearTablaListaPlanificadasDTO(DataTable dt)
        {
        
            return dt.AsEnumerable().Select(row =>
                new WOPlanificadasJDE_DTO
                {
                    IdWOPlanificadasJDE = row.Table.Columns.Contains("IdWOPlanificadasJDE") ? row.Field<int>("IdWOPlanificadasJDE") : 0,
                    IdJDE = row.Table.Columns.Contains("IdJDE") ? row.Field<int>("IdJDE") : 0,
                    IdEstadosWO = row.Table.Columns.Contains("IdEstadosWO") ? row.Field<int>("IdEstadosWO") : 0,
                    FechaSolicitada = row.Table.Columns.Contains("FechaSolicitada") ? row.Field<DateTime>("FechaSolicitada").KindUTC() : DateTime.UtcNow,
                    IdProducto = row.Table.Columns.Contains("IdProducto") ? row.Field<string>("IdProducto") : string.Empty,
                    Cantidad = row.Table.Columns.Contains("Cantidad") ? row.Field<double>("Cantidad") : 0,
                    UOM = row.Table.Columns.Contains("UnidadMedida") ? row.Field<string>("UnidadMedida") : string.Empty,
                    Semana = row.Table.Columns.Contains("Semana") ? row.Field<int>("Semana") : 0,
                    DescripcionProducto = row.Table.Columns.Contains("DescripcionProducto") ? row.Field<string>("DescripcionProducto") : string.Empty,
                    Linea = row.Table.Columns.Contains("Linea") ? row.Field<int>("Linea") : 0,
                    IdLinea = row.Table.Columns.Contains("IdLinea") ? row.Field<string>("IdLinea") : string.Empty,
                    LineasProducto = row.Table.Columns.Contains("LineasProducto") ? row.IsNull("LineasProducto") ?
                        new string[0] //row.Field<string>("IdLinea").Split(new char[] { ',' })
                        : row.Field<string>("LineasProducto").Split(new char[] { ',' }) 
                        : new string[0],
                    FechaCreacion = row.Table.Columns.Contains("Creado") ? row.Field<DateTime>("creado").KindUTC() : DateTime.UtcNow,
                    FechaActualizacion = row.Table.Columns.Contains("Actualizado") ? row.Field<DateTime?>("Actualizado").KindUTC() : DateTime.UtcNow,
                }).ToList();
        }

        public static List<WOSecuenciadasMES_DTO> MapearTablaListaSecuenciadasDTO(DataTable dtplanificadas)
        {
            try
            {
            return dtplanificadas.AsEnumerable().Select(row =>
                new WOSecuenciadasMES_DTO
                {
                  IdWOSecuenciadasMES           = row.Table.Columns.Contains("IdWOSecuenciadasMES") ? row.Field<int>("IdWOSecuenciadasMES") : 0
                  ,IdEstadosWO                  = row.Table.Columns.Contains("IdEstadosWO") ? row.Field<int>("IdEstadosWO") : 0
                  ,IdMES                        = row.Table.Columns.Contains("IdMES") ? row.Field<string>("IdMES") : null
                  ,Cantidad                     = row.Table.Columns.Contains("Cantidad") ? row.Field<double>("Cantidad") : 0
                  ,CantidadOriginal             = row.Table.Columns.Contains("CantidadOriginal") ? row.Field<double>("CantidadOriginal") : 0                    
                  ,UOM                          = row.Table.Columns.Contains("UOM") ? row.Field<string>("UOM") : string.Empty 
                  ,IdLinea                      = row.Table.Columns.Contains("IdLinea") ? row.Field<string>("IdLinea") : string.Empty
                  ,LineasProducto               = row.Table.Columns.Contains("LineasProducto") ? row.Field<string>("LineasProducto").Split(new char[] { ',' }) : new string[0]     
                  ,FechaInicioPlanificada       = row.Table.Columns.Contains("FechaInicioPlanificada") ? row.Field<DateTime>("FechaInicioPlanificada").KindUTC() : DateTime.UtcNow
                  ,FechaFinPlanificada          = row.Table.Columns.Contains("FechaFinPlanificada") ? row.Field<DateTime>("FechaFinPlanificada").KindUTC() : DateTime.UtcNow 
                  ,FechaEntrega                 = row.Table.Columns.Contains("FechaEntrega") ? row.Field<DateTime>("FechaEntrega").KindUTC() : DateTime.UtcNow
                  ,IdProducto                   = row.Table.Columns.Contains("IdProducto") ? row.Field<string>("IdProducto") : string.Empty
                  ,DescripcionProducto          = row.Table.Columns.Contains("DescripcionProducto") ? row.Field<string>("DescripcionProducto") : string.Empty
                  ,Descripcion                  = row.Table.Columns.Contains("Descripcion") ? row.Field<string>("Descripcion") : string.Empty
                  ,VelocidadNominal             = row.Table.Columns.Contains("VelocidadNominal") ? row.Field<double>("VelocidadNominal") : 0   
                  ,CodigoOriginal               = row.Table.Columns.Contains("CodigoOriginal") ? row.Field<string>("CodigoOriginal") : null
                  ,OEEPlanificacion             = row.Table.Columns.Contains("OEEPlanificacion") ? row.Field<double>("OEEPlanificacion") : 0
                  ,AutoAjuste                   = row.Table.Columns.Contains("AutoAjuste") ? row.Field<bool>("AutoAjuste") : false
                  ,TipoPreparacion              = row.Table.Columns.Contains("TipoPreparacion") ? row.Field<string>("TipoPreparacion") : null
                  ,TiempoPreparacion            = row.Table.Columns.Contains("TiempoPreparacion") ? row.Field<int?>("TiempoPreparacion") : null
                  ,Creado                       = row.Table.Columns.Contains("Creado") ? row.Field<DateTime>("Creado").KindUTC() : DateTime.UtcNow                 
                  ,CreadoPor                    = row.Table.Columns.Contains("CreadoPor") ? row.Field<string>("CreadoPor") : string.Empty
                  ,Actualizado                  = row.Table.Columns.Contains("Actualizado") ? row.Field<DateTime?>("Actualizado").KindUTC() : null                 
                  ,ActualizadoPor               = row.Table.Columns.Contains("ActualizadoPor") ? row.Field<string>("ActualizadoPor") : null
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static List<ExportarWO_DTO> MapearTablaListaExportarDTO(DataTable dt)
        {

            return dt.AsEnumerable().Select(row =>
                new ExportarWO_DTO
                {
                    IdWOSecuenciadasMES = row.Table.Columns.Contains("IdWOSecuenciadasMES") ? row.Field<int>("IdWOSecuenciadasMES") : 0,
                    IdMES = row.Table.Columns.Contains("IdMES") ? row.Field<string>("IdMES") : null,
                    IdProducto = row.Table.Columns.Contains("IdProducto") ? row.Field<string>("IdProducto") : string.Empty,
                    Cantidad = row.Table.Columns.Contains("Cantidad") ? row.Field<double>("Cantidad") : 0,
                    UOM = row.Table.Columns.Contains("UOM") ? row.Field<string>("UOM") : string.Empty,
                    IdLinea = row.Table.Columns.Contains("IdLinea") ? row.Field<string>("IdLinea") : string.Empty,
                    FechaInicioPlanificada = row.Table.Columns.Contains("FechaInicioPlanificada") ? row.Field<DateTime>("FechaInicioPlanificada").KindUTC() : DateTime.UtcNow,
                    FechaFinPlanificada = row.Table.Columns.Contains("FechaFinPlanificada") ? row.Field<DateTime>("FechaFinPlanificada").KindUTC() : DateTime.UtcNow,
                    FechaEntrega = row.Table.Columns.Contains("FechaEntrega") ? row.Field<DateTime>("FechaEntrega").KindUTC() : DateTime.UtcNow,
                    Descripcion = row.Table.Columns.Contains("Descripcion") ? row.Field<string>("Descripcion") : string.Empty,
                    CodigoOriginal = row.Table.Columns.Contains("CodigoOriginal") ? row.Field<string>("CodigoOriginal") : null,
                    Estado = row.Table.Columns.Contains("Estado") ? row.Field<string>("Estado") : string.Empty,
                    Accion = row.Table.Columns.Contains("Accion") ? (EXPORTAR_WO_ACCION)row.Field<int>("Accion") : EXPORTAR_WO_ACCION.NADA
                }).ToList();
        }

        public static List<UltimasProducciones_DTO> MapearTablaListaUltimasProduccionesDTO(DataTable dt)
        {
            return dt.AsEnumerable().Select(row =>
            new UltimasProducciones_DTO
            {
                IdLinea = row.Table.Columns.Contains("IdLinea") ? row.Field<string>("IdLinea") : string.Empty,
                FechaInicio = row.Table.Columns.Contains("FechaInicio") ? row.Field<DateTime>("FechaInicio").KindUTC() : DateTime.UtcNow,
                FechaFin = row.Table.Columns.Contains("FechaFin") ? row.Field<DateTime>("FechaFin").KindUTC() : DateTime.UtcNow,
                IdProducto = row.Table.Columns.Contains("IdProducto") ? row.Field<string>("IdProducto") : string.Empty,
            }).ToList();
        }

        public static List<ClaveValorInfo_DTO> MapearTablaListaProductosSIGIDTO(DataTable dt)
        {
            return dt.AsEnumerable().Select(row =>
            new ClaveValorInfo_DTO
            {
                Id = row.Table.Columns.Contains("ID_PRODUCTO") ? row.Field<int>("ID_PRODUCTO") : 0,
                Valor = row.Table.Columns.Contains("DESCRIPCION") ? row.Field<string>("DESCRIPCION") : string.Empty,
                Info = new string[] { row.Table.Columns.Contains("FIRMA") ? row.Field<string>("FIRMA") : string.Empty }
            }).ToList();
        }

        public static List<Configuracion_DTO> MapearTablaListaConfiguracionDTO(DataTable dt)
        {

            return dt.AsEnumerable().Select(row =>
                new Configuracion_DTO
                {
                    Id = row.Table.Columns.Contains("IdConfiguraciones") ? row.Field<int>("IdConfiguraciones") : 0,
                    Clave = row.Table.Columns.Contains("Clave") ? row.Field<string>("Clave") : string.Empty,
                    Valor = row.Table.Columns.Contains("Valor") ? row.Field<string>("Valor") : string.Empty,
                    Orden = row.Table.Columns.Contains("Orden") ? row.Field<int>("Orden") : 0,
                    Tipo = row.Table.Columns.Contains("Tipo") ? row.Field<string>("Tipo") : string.Empty
                }).ToList();
        }

        public static List<InformePlanificacion_DTO> MapearTablaListaInformePlanificacionDTO(DataTable dt)
        {

            return dt.AsEnumerable().Select(row =>
                new InformePlanificacion_DTO
                {
                    Id                          = row.Table.Columns.Contains("Id") ? row.Field<string>("Id") : null
                    ,FechaInicioPlanificada     = row.Table.Columns.Contains("FechaInicioPlanificada") ? row.Field<DateTime>("FechaInicioPlanificada").KindUTC() : DateTime.UtcNow
                    ,FechaFinPlanificada        = row.Table.Columns.Contains("FechaFinPlanificada") ? row.Field<DateTime>("FechaFinPlanificada").KindUTC() : DateTime.UtcNow
                    ,IdLinea                    = row.Table.Columns.Contains("IdLinea") ? row.Field<string>("IdLinea") : string.Empty
                    ,IdProducto                 = row.Table.Columns.Contains("IdProducto") ? row.Field<string>("IdProducto") : string.Empty
                    ,DescripcionProducto        = row.Table.Columns.Contains("DescripcionProducto") ? row.Field<string>("DescripcionProducto") : string.Empty
                    ,Marca                      = row.Table.Columns.Contains("Marca") ? row.Field<string>("Marca") : string.Empty
                    ,Cantidad                   = row.Table.Columns.Contains("Cantidad") ? row.Field<double>("Cantidad") : 0
                    ,UOM                        = row.Table.Columns.Contains("UOM") ? row.Field<string>("UOM") : string.Empty
                    ,EnvasesPorPalet            = row.Table.Columns.Contains("EnvasesPorPalet") ? row.Field<int>("EnvasesPorPalet") : 0
                    ,CajasPorPalet              = row.Table.Columns.Contains("CajasPorPalet") ? row.Field<int>("CajasPorPalet") : 0
                    ,HectolitrosProducto        = row.Table.Columns.Contains("HectolitrosProducto") ? row.Field<double>("HectolitrosProducto") : 0
                    ,VelocidadNominal           = row.Table.Columns.Contains("VelocidadNominal") ? row.Field<double>("VelocidadNominal") : 0
                    ,OEE                        = row.Table.Columns.Contains("OEE") ? row.Field<double>("OEE") : 0
                    ,Descripcion                = row.Table.Columns.Contains("Descripcion") ? row.Field<string>("Descripcion") : string.Empty
                }).ToList();
        }
        
        public static List<JustificacionExportacion_DTO> MapearTablaListaJustificacionExportacionDTO(DataTable dt)
        {

            return dt.AsEnumerable().Select(row =>
                new JustificacionExportacion_DTO
                {
                    IdJustificacion             = row.Table.Columns.Contains("IdJustificacion") ? row.Field<int>("IdJustificacion") : 0
                    ,Anio                       = row.Table.Columns.Contains("Anio") ? row.Field<int>("Anio") : 0
                    ,Semana                     = row.Table.Columns.Contains("Semana") ? row.Field<int>("Semana") : 0
                    ,Linea                      = row.Table.Columns.Contains("Linea") ? row.Field<string>("Linea") : string.Empty
                    ,IdMotivo                   = row.Table.Columns.Contains("IdMotivo") ? row.Field<string>("IdMotivo") : string.Empty
                    ,Motivo                     = row.Table.Columns.Contains("Motivo") ? row.Field<string>("Motivo") : string.Empty
                    ,DescripcionMotivo          = row.Table.Columns.Contains("DescripcionMotivo") ? row.Field<string>("DescripcionMotivo") : string.Empty
                    ,Comentario                 = row.Table.Columns.Contains("Comentario") ? row.Field<string>("Comentario") : string.Empty
                    ,FechaCreado                = row.Table.Columns.Contains("FechaCreado") ? row.Field<DateTime>("FechaCreado").KindUTC() : DateTime.UtcNow
                    ,Creado                     = row.Table.Columns.Contains("Creado") ? row.Field<string>("Creado") : string.Empty
                    ,FechaActualizado           = row.Table.Columns.Contains("FechaActualizado") && !row.IsNull("FechaActualizado") ? row.Field<DateTime?>("FechaActualizado").KindUTC() : null
                    ,Actualizado                = row.Table.Columns.Contains("Actualizado") ? row.Field<string>("Actualizado") : null
                }).ToList();
        }
    }
}

