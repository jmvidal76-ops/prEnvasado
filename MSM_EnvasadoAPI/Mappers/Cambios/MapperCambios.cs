using MSM_EnvasadoAPI.Models.Cambios;
using MSM_EnvasadoAPI.Models.General;
using MSM_EnvasadoAPI.Services.General;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace MSM_EnvasadoAPI.Mappers.Cambios
{
    public class MapperCambios
    {
        public static List<Cambios_DTO> MapearTablaListaDTO(DataTable dt, IGeneralService generalService)
        {
            return dt.AsEnumerable().Select(row =>
                new Cambios_DTO
                {
                    Id = row.Table.Columns.Contains("Id") ? row.Field<string>("Id") : string.Empty,
                    IdLinea = row.Table.Columns.Contains("IdLinea") ? row.Field<string>("IdLinea") : string.Empty,
                    Linea = row.Table.Columns.Contains("Linea") ? row.Field<int?>("Linea") : null,
                    NumLineaDescripcion = row.Table.Columns.Contains("NumLineaDescripcion") ? row.Field<string>("NumLineaDescripcion") : string.Empty,
                    DescripcionLinea = row.Table.Columns.Contains("DescripcionLinea") ? row.Field<string>("DescripcionLinea") : string.Empty,
                    InicioReal = row.Table.Columns.Contains("InicioReal") ? row.Field<DateTime?>("InicioReal") : null,
                    InicioUTC = row.Table.Columns.Contains("InicioUTC") ? row.Field<DateTime?>("InicioUTC") : null,
                    TipoTurnoId = row.Table.Columns.Contains("TipoTurnoId") ? row.Field<string>("TipoTurnoId") : string.Empty,
                    TipoTurno = row.Table.Columns.Contains("TipoTurno") ? row.Field<string>("TipoTurno") : string.Empty,
                    FechaTurno = row.Table.Columns.Contains("FechaTurno") ? row.Field<DateTime>("FechaTurno") : DateTime.MinValue,
                    OrdenSaliente = row.Table.Columns.Contains("OrdenSaliente") ? row.Field<string>("OrdenSaliente") : string.Empty,
                    IDProductoSaliente = row.Table.Columns.Contains("IDProductoSaliente") ? row.Field<string>("IDProductoSaliente") : string.Empty,
                    ProductoSaliente = row.Table.Columns.Contains("ProductoSaliente") ?
                        string.Join(" ", (row.Field<string>("ProductoSaliente") ?? string.Empty).Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)) : string.Empty,
                    OrdenEntrante = row.Table.Columns.Contains("OrdenEntrante") ? row.Field<string>("OrdenEntrante") : string.Empty,
                    IDProductoEntrante = row.Table.Columns.Contains("IDProductoEntrante") ? row.Field<string>("IDProductoEntrante") : string.Empty,
                    ProductoEntrante = row.Table.Columns.Contains("ProductoEntrante") ?
                        string.Join(" ", (row.Field<string>("ProductoEntrante") ?? string.Empty).Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)) : string.Empty,
                    MinutosFinal1 = row.Table.Columns.Contains("MinutosFinal1") ? row.Field<int>("MinutosFinal1") : 0,
                    MinutosFinal2 = row.Table.Columns.Contains("MinutosFinal2") ? row.Field<int>("MinutosFinal2") : 0,
                    MinutosObjetivo1 = row.Table.Columns.Contains("MinutosObjetivo1") ? row.Field<int>("MinutosObjetivo1") : 0,
                    MinutosObjetivo2 = row.Table.Columns.Contains("MinutosObjetivo2") ? row.Field<int>("MinutosObjetivo2") : 0,
                    ID_CAMBIO = row.Table.Columns.Contains("ID_CAMBIO") ? row.Field<long?>("ID_CAMBIO") : null,
                    EstadoAct = row.Table.Columns.Contains("EstadoAct") ? row.Field<string>("EstadoAct") : string.Empty,
                    IndicadorLlenadora = string.Empty,
                    IndicadorPaletizadora = string.Empty,
                    TiempoPreactor = row.Table.Columns.Contains("TiempoPreactor") ? row.Field<int>("TiempoPreactor") : 0,
                })
                .Select(e =>
                {
                    e.IndicadorLlenadora = e.MinutosFinal1 <= e.MinutosObjetivo1 ? generalService.ObtenerColorSemaforo(SemaforoColor.VERDE) : generalService.ObtenerColorSemaforo(SemaforoColor.ROJO);
                    e.IndicadorPaletizadora = e.MinutosFinal2 <= e.MinutosObjetivo2 ? generalService.ObtenerColorSemaforo(SemaforoColor.VERDE) : generalService.ObtenerColorSemaforo(SemaforoColor.ROJO);

                    return e;

                }).ToList();
        }
    }
}

