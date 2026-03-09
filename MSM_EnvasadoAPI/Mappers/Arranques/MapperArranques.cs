using MSM_EnvasadoAPI.Models.Arranques;
using MSM_EnvasadoAPI.Models.General;
using MSM_EnvasadoAPI.Services.General;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace MSM_EnvasadoAPI.Mappers.Arranques
{
    public class MapperArranques
    {
        public static List<Arranques_DTO> MapearTablaListaDTO(DataTable dt, IGeneralService generalService)
        {
            return dt.AsEnumerable().Select(row =>
                new Arranques_DTO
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
                    FechaTurno = row.Table.Columns.Contains("FechaTurno") ? row.Field<DateTime?>("FechaTurno") : null,
                    IDProductoEntrante = row.Table.Columns.Contains("IDProductoEntrante") ? row.Field<string>("IDProductoEntrante") : string.Empty,
                    ProductoEntrante = row.Table.Columns.Contains("ProductoEntrante") ? 
                        string.Join(" ", (row.Field<string>("ProductoEntrante") ?? string.Empty).Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)) : string.Empty,
                    MinutosFinal1 = row.Table.Columns.Contains("MinutosFinal1") ? row.Field<int>("MinutosFinal1") : 0,
                    MinutosFinal2 = row.Table.Columns.Contains("MinutosFinal2") ? row.Field<int>("MinutosFinal2") : 0,
                    MinutosObjetivo1 = row.Table.Columns.Contains("MinutosObjetivo1") ? row.Field<int>("MinutosObjetivo1") : 0,
                    MinutosObjetivo2 = row.Table.Columns.Contains("MinutosObjetivo2") ? row.Field<int>("MinutosObjetivo2") : 0,
                    TipoArranque = row.Table.Columns.Contains("TipoArranque") ? row.Field<int>("TipoArranque") : 0,
                    ID_ARRANQUE = row.Table.Columns.Contains("ID_ARRANQUE") ? row.Field<long?>("ID_ARRANQUE") : null,
                    EstadoAct = row.Table.Columns.Contains("EstadoAct") ? row.Field<string>("EstadoAct") : string.Empty,
                    DESC_ARRANQUE = row.Table.Columns.Contains("DESC_ARRANQUE") ? row.Field<string>("DESC_ARRANQUE") : string.Empty,
                    IndicadorLlenadora = string.Empty,
                    IndicadorPaletizadora = string.Empty,
                    TiempoPreactor = row.Table.Columns.Contains("TiempoPreactor") ? row.Field<int>("TiempoPreactor") : 0,
                })
                .Select(e =>
                {
                    if (e.MinutosFinal1 <= e.MinutosObjetivo1)
                    {
                        e.IndicadorLlenadora = generalService.ObtenerColorSemaforo(SemaforoColor.VERDE);
                    }
                    else
                    {
                        e.IndicadorLlenadora = generalService.ObtenerColorSemaforo(SemaforoColor.ROJO);
                    }

                    if (e.MinutosFinal2 <= e.MinutosObjetivo2)
                    {
                        e.IndicadorPaletizadora = generalService.ObtenerColorSemaforo(SemaforoColor.VERDE);
                    }
                    else
                    {
                        e.IndicadorPaletizadora = generalService.ObtenerColorSemaforo(SemaforoColor.ROJO);
                    }

                    return e;

                }).ToList();
        }
    }
}

