using Microsoft.Extensions.Configuration;
using MSM_EnvasadoAPI.Mappers.General;
using MSM_EnvasadoAPI.Mappers.PropiedadesMMPP;
using MSM_EnvasadoAPI.Models.General;
using MSM_EnvasadoAPI.Models.PropiedadesMMPP;
using MSM_EnvasadoAPI.Queries.PropiedadesMMPP;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Services.PropiedadesMMPP
{
    public class PropiedadesMMPPService: IPropiedadesMMPPService
    {
        private readonly IConfiguration _configuration;
        private readonly string _sqlDataSource;

        public PropiedadesMMPPService(IConfiguration configuration)
        {
            _configuration = configuration;
            _sqlDataSource = _configuration.GetConnectionString("EnvasadoConnection");
        }

        public List<PropiedadesMMPP_DTO> ObtenerPropiedadesMMPPConPropiedades()
        {
            List<PropiedadesMMPP_DTO> result = new();
            string query = PropiedadesMMPP_Queries.ObtenerPropiedadesMMPPConPropiedades;

            DataTable table = new();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        result = MapperPropiedadesMMPP.MapearTablaListaDTOPropiedadesMMPP(table);
                        myReader.Close();
                        myCon.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }

        public List<PropiedadesMMPP_DTO> ObtenerPropiedadesMMPPSoloConPropiedadInicial()
        {
            List<PropiedadesMMPP_DTO> result = new();
            string query = PropiedadesMMPP_Queries.ObtenerPropiedadesMMPPSoloConPropiedadInicial;

            DataTable table = new();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        result = MapperPropiedadesMMPP.MapearTablaListaDTOPropiedadesMMPP(table);
                        myReader.Close();
                        myCon.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }

        public List<PropiedadesMMPP_DTO> ObtenerPropiedadesMMPPSinPropiedades()
        {
            List<PropiedadesMMPP_DTO> result = new();
            string query = PropiedadesMMPP_Queries.ObtenerPropiedadesMMPPSinPropiedades;

            DataTable table = new();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        result = MapperPropiedadesMMPP.MapearTablaListaDTOPropiedadesMMPP(table);
                        myReader.Close();
                        myCon.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }

        public List<PropiedadesMMPP_DTO> ObtenerMMPPTiposValoresPorEANIdMaterial(string codigoEAN, string codigoMaterial)
        {
            List<PropiedadesMMPP_DTO> result = new();
            string query = PropiedadesMMPP_Queries.ObtenerMMPPTiposValoresPorEANIdMaterial;

            DataTable table = new();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@codigoEAN", codigoEAN);
                        myCommand.Parameters.AddWithValue("@codigoJDE", codigoMaterial);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        result = MapperPropiedadesMMPP.MapearTablaListaDTOPropiedadesMMPP(table);
                        myReader.Close();
                        myCon.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }

        public List<ClaveValor_DTO> ObtenerPropiedadesMMPPTipos()
        {
            List<ClaveValor_DTO> result = new();
            string query = PropiedadesMMPP_Queries.ObtenerPropiedadesMMPPTipos;

            DataTable table = new();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        result = MapperClaveValor.MapearTablaListaDTOClaveValor(table);
                        myReader.Close();
                        myCon.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }

        public List<ClaveValor_DTO> ObtenerPropiedadesMMPPValoresPorTipo(int idTipoPropiedad)
        {
            List<ClaveValor_DTO> result = new();
            string query = PropiedadesMMPP_Queries.ObtenerPropiedadesMMPPValoresPorTipo;

            DataTable table = new();
            SqlDataReader myReader;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@idTipoPropiedad", idTipoPropiedad);
                        myReader = myCommand.ExecuteReader();
                        table.Load(myReader);
                        result = MapperClaveValor.MapearTablaListaDTOClaveValor(table);
                        myReader.Close();
                        myCon.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return result;
        }

        public bool CrearPropiedadMMPP(List<PropiedadesMMPP_DTO> propiedadesMMPP)
        {
            string query = PropiedadesMMPP_Queries.CrearPropiedadMMPP;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();

                    foreach (var dato in propiedadesMMPP)
                    {
                        using (SqlCommand myCommand = new SqlCommand(query, myCon))
                        {
                            myCommand.Parameters.AddWithValue("@codigoEAN", dato.CodigoEAN);
                            myCommand.Parameters.AddWithValue("@codigoJDE", dato.CodigoMaterial);
                            myCommand.Parameters.AddWithValue("@idTipoPropiedad", dato.DescripcionPropiedad);
                            myCommand.Parameters.AddWithValue("@idValor", dato.Valor);
                            myCommand.Parameters.AddWithValue("@unidadMedida", dato.UnidadMedida);
                            myCommand.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch
            {
                return false;
            }

            return true;
        }

        public bool EditarPropiedadMMPP(PropiedadesMMPP_DTO propiedadesMMPP)
        {
            string query = PropiedadesMMPP_Queries.EditarPropiedadMMPP;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@idPropiedad", propiedadesMMPP.IdPropiedad);
                        myCommand.Parameters.AddWithValue("@idTipoPropiedad", propiedadesMMPP.DescripcionPropiedad);
                        myCommand.Parameters.AddWithValue("@idValor", propiedadesMMPP.Valor);
                        myCommand.ExecuteNonQuery();
                        myCon.Close();
                    }
                }
            }
            catch
            {
                return false;
            }

            return true;
        }

        public bool EliminarPropiedadMMPP(int idPropiedad)
        {
            string query = PropiedadesMMPP_Queries.EliminarPropiedadMMPP;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();
                    using (SqlCommand myCommand = new SqlCommand(query, myCon))
                    {
                        myCommand.Parameters.AddWithValue("@idPropiedad", idPropiedad);
                        myCommand.ExecuteNonQuery();
                        myCon.Close();
                    }
                }
            }
            catch
            {
                return false;
            }

            return true;
        }

        public bool FijarSinPropiedades(List<PropiedadesMMPP_DTO> datos)
        {
            string query = PropiedadesMMPP_Queries.FijarSinPropiedades;

            try
            {
                using (SqlConnection myCon = new SqlConnection(_sqlDataSource))
                {
                    myCon.Open();

                    foreach (var dato in datos)
                    {
                        using (SqlCommand myCommand = new SqlCommand(query, myCon))
                        {
                            myCommand.Parameters.AddWithValue("@codigoEAN", dato.CodigoEAN);
                            myCommand.Parameters.AddWithValue("@codigoJDE", dato.CodigoMaterial);
                            myCommand.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch
            {
                return false;
            }

            return true;
        }
    }
}
