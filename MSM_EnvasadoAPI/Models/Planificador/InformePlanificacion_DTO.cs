using MSM_EnvasadoAPI.Models.General;
using MSM_EnvasadoAPI.Models.Turnos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Models.Planificador
{
    public class InformePlanificacionExcel_DTO
    {
        public List<InformePlanificacion_DTO> Datos { get; set; }
        public List<TurnosConBreak_DTO> Turnos { get; set; }

        public List<ParamsLinea_DTO> ParamsLinea { get; set; }

        public InformePlanificacionExcel_DTO()
        {
            Datos = new List<InformePlanificacion_DTO>();
            Turnos = new List<TurnosConBreak_DTO>();
            ParamsLinea = new List<ParamsLinea_DTO>();
        }
    }

    public class InformePlanificacion_DTO
    {
        public string Id { get; set; }
        public DateTime FechaInicioPlanificada { get; set; }
        public DateTime FechaFinPlanificada { get; set; }
        public string IdLinea { get; set; }
        public string IdProducto { get; set; }
        public string DescripcionProducto { get; set; }
        public string Marca { get; set; }
        public double Cantidad { get; set; }        
        public string UOM { get; set; }
        public int EnvasesPorPalet { get; set; }
        public int CajasPorPalet { get; set; }
        public double HectolitrosProducto { get; set; }
        public double VelocidadNominal { get; set; }
        public double OEE { get; set; }        
        public string Descripcion { get; set; }        

        public double CantidadPorDuracion(double duracion)
        {
            return (duracion * (this.VelocidadNominal * this.OEE / 100)) / this.EnvasesPorPalet;
        }

        public double Duracion
        {
            get
            {
                return Math.Ceiling(((this.Cantidad * this.EnvasesPorPalet) / (this.VelocidadNominal * this.OEE / 100)) * 60);
            }
        }        
    }
}
