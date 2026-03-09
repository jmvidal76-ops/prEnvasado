using MSM_EnvasadoAPI.Models.General;
using MSM_EnvasadoAPI.Models.PropiedadesMMPP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Services.PropiedadesMMPP
{
    public interface IPropiedadesMMPPService
    {
        List<PropiedadesMMPP_DTO> ObtenerPropiedadesMMPPConPropiedades();
        List<PropiedadesMMPP_DTO> ObtenerPropiedadesMMPPSoloConPropiedadInicial();
        List<PropiedadesMMPP_DTO> ObtenerPropiedadesMMPPSinPropiedades();
        List<PropiedadesMMPP_DTO> ObtenerMMPPTiposValoresPorEANIdMaterial(string codigoEAN, string codigoMaterial);
        List<ClaveValor_DTO> ObtenerPropiedadesMMPPTipos();
        List<ClaveValor_DTO> ObtenerPropiedadesMMPPValoresPorTipo(int idTipoPropiedad);
        bool CrearPropiedadMMPP(List<PropiedadesMMPP_DTO> propiedadesMMPP);
        bool EditarPropiedadMMPP(PropiedadesMMPP_DTO propiedadesMMPP);
        bool EliminarPropiedadMMPP(int idPropiedad);
        bool FijarSinPropiedades(List<PropiedadesMMPP_DTO> datos);

    }
}
