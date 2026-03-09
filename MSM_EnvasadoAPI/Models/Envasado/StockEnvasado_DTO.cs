using System;

namespace MSM_EnvasadoAPI.Models.Envasado
{
    public class StockEnvasado_DTO
    {
        public string IdMaterial { get; set; }
        public string DescripcionMaterial { get; set; }
        public string IdClaseMaterial { get; set; }
        public string IdSubClaseMaterial { get; set; }
        public int IdProveedor { get; set; }
        public string DescripcionProveedor { get; set; }
        public int IdStock { get; set; }
        public int? PaletsDisponibles { get; set; }
        public int? UnidadesDisponibles { get; set; }
        public int? UnidadesSolicitadas { get; set; }
        public string CalculoPalets { get; set; }
        public string EAN { get; set; }
        public string LoteProveedor { get; set; }
        public DateTime? FechaCaducidad { get; set; }
        public DateTime? FechaEntradaPlanta { get; set; }
        public DateTime? Creado { get; set; }
        public string CreadoPor { get; set; }
        public DateTime? Actualizado { get; set; }
        public string ActualizadoPor { get; set; }
    }
}
