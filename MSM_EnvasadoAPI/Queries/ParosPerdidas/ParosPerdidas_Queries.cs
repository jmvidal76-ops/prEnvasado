using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Queries.ParosPerdidas
{
    public class ParosPerdidas_Queries
    {
		// La query tiene en cuenta que las pérdidas con duración menor a un parámetro de planta no hay que justificarlas,
		// por lo que no se incluyen en la cuenta
        public static readonly string ObtenerPorcentajeSinJustificar = @"
		SELECT PorcentajeSinJustificar = (CONVERT(decimal(8, 4), SUM(case when Justificado = 0 then 1 else 0 end)) / SUM(1)) * 100 
		FROM
			(SELECT IdTipoParoPerdida, justificado, DUR = DuracionBajaVelocidad + DuracionParosMenores, V.VALOR_INT 
			FROM ParosPerdidas P
			JOIN (SELECT PL.FK_LINEA_ID, VALOR_INT
			FROM COB_MSM_PARAMETROS_LINEA_ADMIN PL
			INNER JOIN COB_MSM_TIPOS_PARAMETRO P ON P.PARAMETRO_ID = PL.FK_PARAMETRO_ID
			WHERE P.PARAMETRO_ID = 4) V ON V.FK_LINEA_ID = P.IdLinea
			WHERE Turno = @IdTurno) A
			WHERE CASE WHEN IdTipoParoPerdida = (
				SELECT ID_PARO
				FROM COB_MSM_PAROS
				WHERE DESC_PARO like 'p%rdida%producci%n') 
				AND DUR < VALOR_INT THEN 0 ELSE 1 END = 1";
    }
}
