using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace MSM_EnvasadoAPI.Queries.Cambios
{
    public class Cambios_Queries
    {
        public static readonly string ObtenerCambiosFiltro = @"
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
                ,OrdenSaliente 
                ,IDProductoSaliente 
                ,ProductoSaliente 
                ,OrdenEntrante
                ,IDProductoEntrante
                ,ProductoEntrante
                ,MinutosFinal1
                ,MinutosFinal2
                ,MinutosObjetivo1
                ,MinutosObjetivo2
                ,ID_CAMBIO
                ,EstadoAct
                ,IndicadorLlenadora
                ,IndicadorPaletizadora
                ,TiempoPreactor
        FROM OrdenesCambio oc
        where IdLinea = @idLinea AND TipoTurnoId = @idTipoTurno AND FechaTurno = @fechaTurno
        order by InicioReal desc";
    }
}
