using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Queries.PropiedadesMMPP
{
    public class PropiedadesMMPP_Queries
    {
        public static readonly string ObtenerPropiedadesMMPPConPropiedades = @"
        SELECT 
            P.IdPropiedad,
            P.CodigoEAN,
            P.CodigoJDE AS CodigoMaterial,
            M.Nombre AS DescripcionMaterial,
            P.UnidadMedida,
            M.IdProveedor,
            M.Proveedor AS DescripcionProveedor
        FROM PropiedadesMMPPEnvasado P
        INNER JOIN [MES_MSM_Trazabilidad].[MAT].[vMaestroEAN] M ON M.EAN = P.CodigoEAN AND M.IdMaterial = P.CodigoJDE
        WHERE P.DescripcionPropiedad = 'Habilitar Propiedades' AND P.Valor='1'
        AND EXISTS (SELECT 1
                    FROM PropiedadesMMPPEnvasado A 
                    WHERE P.CodigoEAN = A.CodigoEAN AND P.CodigoJDE = A.CodigoJDE AND A.DescripcionPropiedad != 'Habilitar Propiedades')
        ORDER BY P.CodigoEAN, P.CodigoJDE";

        public static readonly string ObtenerPropiedadesMMPPSoloConPropiedadInicial = @"
        SELECT 
            P.IdPropiedad,
            P.CodigoEAN,
            P.CodigoJDE AS CodigoMaterial,
            M.Nombre AS DescripcionMaterial,
            P.UnidadMedida,
            M.IdProveedor,
            M.Proveedor AS DescripcionProveedor
        FROM PropiedadesMMPPEnvasado P
        INNER JOIN [MES_MSM_Trazabilidad].[MAT].[vMaestroEAN] M ON M.EAN = P.CodigoEAN AND M.IdMaterial = P.CodigoJDE
        WHERE P.DescripcionPropiedad = 'Habilitar Propiedades' AND P.Valor='1' 
        AND NOT EXISTS (SELECT 1 
                        FROM PropiedadesMMPPEnvasado A 
                        WHERE P.CodigoEAN = A.CodigoEAN AND P.CodigoJDE = A.CodigoJDE AND A.DescripcionPropiedad != 'Habilitar Propiedades')
        ORDER BY P.CodigoEAN, P.CodigoJDE";

        public static readonly string ObtenerPropiedadesMMPPSinPropiedades = @"
        SELECT 
            P.IdPropiedad,
            P.CodigoEAN,
            P.CodigoJDE AS CodigoMaterial,
            M.Nombre AS DescripcionMaterial,
            P.UnidadMedida,
            M.IdProveedor,
            M.Proveedor AS DescripcionProveedor
        FROM PropiedadesMMPPEnvasado P
        INNER JOIN [MES_MSM_Trazabilidad].[MAT].[vMaestroEAN] M ON M.EAN = P.CodigoEAN AND M.IdMaterial = P.CodigoJDE
        WHERE P.DescripcionPropiedad = 'Habilitar Propiedades' AND P.Valor='0'
        ORDER BY P.CodigoEAN, P.CodigoJDE";

        public static readonly string ObtenerMMPPTiposValoresPorEANIdMaterial = @"
        SELECT IdPropiedad, CodigoEAN, CodigoJDE AS CodigoMaterial, DescripcionPropiedad, Valor, UnidadMedida
        FROM PropiedadesMMPPEnvasado 
        WHERE CodigoEAN = @codigoEAN AND CodigoJDE = @codigoJDE";

        public static readonly string ObtenerPropiedadesMMPPTipos = @"SELECT IdTipoPropiedad AS Id, Nombre AS Valor FROM PropiedadesMMPPTipos";

        public static readonly string ObtenerPropiedadesMMPPValoresPorTipo = @"
        SELECT IdValor AS Id, Nombre AS Valor FROM PropiedadesMMPPValores WHERE IdTipoPropiedad = @idTipoPropiedad";

        public static readonly string CrearPropiedadMMPP = @"
        DECLARE @descripcionPropiedad nvarchar(250), @valor nvarchar(50), @valorHabilitar nvarchar(50)
        
        SET @descripcionPropiedad = (SELECT Nombre FROM PropiedadesMMPPTipos WHERE IdTipoPropiedad = @idTipoPropiedad)
        SET @valor = (SELECT Nombre FROM PropiedadesMMPPValores WHERE IdValor = @idValor)

        INSERT INTO PropiedadesMMPPEnvasado VALUES (@codigoEAN, @codigoJDE, @descripcionPropiedad, @valor, @unidadMedida)

        SELECT @valorHabilitar = Valor FROM PropiedadesMMPPEnvasado WHERE CodigoEAN = @codigoEAN AND CodigoJDE = @codigoJDE AND DescripcionPropiedad = 'Habilitar Propiedades'

        IF @valorHabilitar = 0
        BEGIN
            UPDATE PropiedadesMMPPEnvasado
            SET Valor = 1
            WHERE CodigoEAN = @codigoEAN AND CodigoJDE = @codigoJDE AND DescripcionPropiedad = 'Habilitar Propiedades'
        END";

        public static readonly string EditarPropiedadMMPP = @"
        DECLARE @descripcionPropiedad nvarchar(250), @valor nvarchar(50)
        SET @descripcionPropiedad = (SELECT Nombre FROM PropiedadesMMPPTipos WHERE IdTipoPropiedad = @idTipoPropiedad)
        SET @valor = (SELECT Nombre FROM PropiedadesMMPPValores WHERE IdValor = @idValor)
        
        UPDATE PropiedadesMMPPEnvasado 
        SET DescripcionPropiedad = @descripcionPropiedad,
            Valor = @valor
        WHERE IdPropiedad = @idPropiedad";

        public static readonly string EliminarPropiedadMMPP = @"
        DECLARE @codigoEAN nvarchar(25), @codigoJDE nvarchar(25)
        SELECT @codigoEAN = CodigoEAN, @codigoJDE = CodigoJDE FROM PropiedadesMMPPEnvasado WHERE IdPropiedad = @idPropiedad

        DELETE FROM PropiedadesMMPPEnvasado WHERE IdPropiedad = @idPropiedad

        IF (SELECT COUNT(*) FROM PropiedadesMMPPEnvasado WHERE CodigoEAN = @codigoEAN AND CodigoJDE = @codigoJDE) = 1
        BEGIN
            UPDATE PropiedadesMMPPEnvasado
            SET Valor = 0
            WHERE CodigoEAN = @codigoEAN AND CodigoJDE = @codigoJDE AND DescripcionPropiedad = 'Habilitar Propiedades'
        END";

        public static readonly string FijarSinPropiedades = @"
        DELETE FROM PropiedadesMMPPEnvasado WHERE CodigoEAN = @codigoEAN AND CodigoJDE = @codigoJDE AND DescripcionPropiedad != 'Habilitar Propiedades'
        
        UPDATE PropiedadesMMPPEnvasado 
        SET Valor = 0
        WHERE CodigoEAN = @codigoEAN AND CodigoJDE = @codigoJDE AND DescripcionPropiedad = 'Habilitar Propiedades'";
    }
}
