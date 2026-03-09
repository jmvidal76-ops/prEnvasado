using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace MSM_EnvasadoAPI.Queries.Productos
{
    public class Productos_Queries
    {
        public static readonly string ObtenerRelacionesEnvasesProductos = @"
        SELECT 
            IdProducto = convert(int, P.IdProducto)
	        ,P.Descripcion
	        ,P.UdMedida
	        ,m.CPBPorPalet
	        ,m.EnvasesPorPalet
	        ,HectolitrosEnvase = convert(decimal(15,6), m.HectolitrosEnvase)
        FROM Productos P
        join MaestroArticulosInterspec m on convert(nvarchar(20), P.IdProducto) = m.CodigoExpedicion
        join (SELECT ID_PRODUCTO FROM COB_MSM_PARAMETROS_LINEA_PRODUCTO GROUP BY ID_PRODUCTO) LP ON LP.ID_PRODUCTO = P.IdProducto
        WHERE p.UdMedida in ('PL','MD')
        ";

        public static readonly string ObtenerHectolitrosProducto = @"
        SELECT HectolitrosEnvase FROM dbo.MaestroArticulosInterspec WHERE CodigoExpedicion = @producto";

        public static readonly string ObtenerEnvasesCajasPaletProducto = @"
        SELECT CAST(EnvasesPorPalet AS int) AS EnvasesPorPalet, CAST(CPBPorPalet AS int) AS CajasPorPalet, UOMCajaEnvaseRetornable AS UOM 
        FROM dbo.MaestroArticulosInterspec WHERE CodigoExpedicion = @producto";
    }
}
