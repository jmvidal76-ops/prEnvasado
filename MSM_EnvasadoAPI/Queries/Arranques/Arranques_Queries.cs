using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace MSM_EnvasadoAPI.Queries.Arranques
{
    public class Arranques_Queries
    {
        public static readonly string ObtenerArranquesFiltro = @"
        SELECT Id
                ,IdLinea
                ,Linea
                ,NumLineaDescripcion
                ,DescripcionLinea
                ,InicioReal = case when InicioReal is not null then convert(datetime, FORMAT(InicioReal, 'yyyyMMdd HH:mm:ss')) else null end
                ,InicioUTC
                ,TipoTurnoId
                ,TipoTurno
                ,FechaTurno
                ,IDProductoEntrante
                ,ProductoEntrante
                ,MinutosFinal1
                ,MinutosFinal2
                ,MinutosObjetivo1
                ,MinutosObjetivo2
                ,TipoArranque
                ,ID_ARRANQUE = oa.ID_ARRANQUE
                ,EstadoAct
	            ,DESC_ARRANQUE = ta.DESC_ARRANQUE                
                ,TiempoPreactor 
        FROM OrdenesArranque oa
        join TIPOS_ARRANQUE ta on oa.TipoArranque = ta.ID_ARRANQUE
        where IdLinea = @idLinea AND TipoTurnoId = @idTipoTurno AND FechaTurno = @fechaTurno
        order by InicioReal desc";
    }
}
