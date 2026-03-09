using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Mappers.Productos;
using MSM_EnvasadoAPI.Models.Productos;
using MSM_EnvasadoAPI.Queries.Productos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace MSM_EnvasadoAPI.Services.Productos
{
    public class ProductosService : IProductosService
    {
        private readonly IConfiguration _configuration;
        private readonly string _sqlDataSource;

        public ProductosService(IConfiguration configuration)
        {
            _configuration = configuration;
            _sqlDataSource = _configuration.GetConnectionString("EnvasadoConnection");
        }

        public List<RelacionProductos_DTO> ObtenerRelacionesEnvasesProductos()
        {
            List<RelacionProductos_DTO> result = new();
            string query = Productos_Queries.ObtenerRelacionesEnvasesProductos;

            DataTable table = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        using (SqlDataReader myReader = myCommand.ExecuteReader())
                        {
                            table.Load(myReader);
                            result = MapperProductos.MapearTablaListaDTO(table);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }

        public double ObtenerHectolitrosProducto(string producto)
        {
            double result = 0;
            string query = Productos_Queries.ObtenerHectolitrosProducto;

            DataTable table = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@producto", producto);
                        using (SqlDataReader myReader = myCommand.ExecuteReader())
                        {
                            table.Load(myReader);
                            result = Convert.ToDouble(table.Rows[0]["HectolitrosEnvase"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }

        public EnvasesCajasPaletProducto_DTO ObtenerEnvasesCajasPaletProducto(string producto)
        {
            EnvasesCajasPaletProducto_DTO result = new();
            string query = Productos_Queries.ObtenerEnvasesCajasPaletProducto;

            DataTable table = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@producto", producto);
                        using (SqlDataReader myReader = myCommand.ExecuteReader())
                        {
                            table.Load(myReader);
                            result = MapperProductos.MapearTablaDTOEnvasesCajas(table);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }

        public List<MaterialDetalle_DTO> ObtenerMaterialesProducto(string IdProducto)
        {
            List<MaterialDetalle_DTO> result = new();

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    using (SqlCommand comando = new SqlCommand("[MES_ObtenerDetalleMateriales]", myCon))
                    {
                        comando.CommandType = CommandType.StoredProcedure;
                        comando.Parameters.AddWithValue("@codigoProducto", IdProducto);

                        myCon.Open();
                        SqlDataReader dr = comando.ExecuteReader();

                        while (dr.Read())
                        {
                            var materialDetalle = new MaterialDetalle_DTO
                            {
                                IdMaterial = dr["IdMaterial"] != DBNull.Value ? dr["IdMaterial"].ToString() : string.Empty,
                                NombreMaterial = dr["NombreMaterial"] != DBNull.Value ? dr["NombreMaterial"].ToString() : string.Empty,
                                Cantidad = dr["Cantidad"] != DBNull.Value ? Convert.ToDecimal(dr["Cantidad"]) : 0m,
                                UnidadMedida = dr["UnidadMedida"] != DBNull.Value ? dr["UnidadMedida"].ToString() : string.Empty
                            };

                            result.Add(materialDetalle);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }
    }
}

