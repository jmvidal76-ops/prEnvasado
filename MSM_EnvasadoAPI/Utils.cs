using MSM_EnvasadoAPI.Models.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI
{
    public class Utils
    {
        /// <summary>
        /// Devuelve un objeto de tipo Tuple, que contiene en el Item1 la query a ejecutar contra la BBDD (que pasarle al Command) ya preparada,
        /// y en el Item2 la lista de parámetros que añadirle al command para que entren a la query
        /// </summary>
        /// <param name="queryTemplate"> plantilla de la query (normalmente un update). Deve contener la clave #PARAMS# que es la que se sustituirá por los campos</param>
        /// <param name="idField">Nombre del campo Id de la tabla para usar en el update</param>
        /// <param name="patch">Objeto con las operaciones a realizar en cada campo del modelo</param>
        /// <param name="mapper">En el caso de que algún campo del modelo enviado no coincida con su nombre en la tabla de BBDD, se pueden mapear aquí</param>
        /// <returns></returns>
        public static Tuple<string, Dictionary<string, object>> CreatePatchQuery(string queryTemplate, MPatchOperation patch, string idField = "Id", Dictionary<string, string> mapper = null)
        {
            var updateFields = new List<string>();
            var changedFields = new Dictionary<string, object>();

            foreach(var op in patch.Patches)
            {
                // Es posible que el campo del modelo DTO no coincida con el campo de BBDD, aquí se comprueba y se cambia si es necesario
                var key = op.Path.TrimStart('/');

                if (mapper != null)
                {
                    var mapped = mapper.GetValueOrDefault(key);
                    if (mapped != null)
                    {
                        key = mapped;
                    }
                }
                if (op.Op == PatchOperation.Replace
                    || op.Op == PatchOperation.Add)
                {
                    updateFields.Add($"{key} = @{key}");
                    changedFields["@" + key] = op.Value;
                }
                else if (op.Op == PatchOperation.Remove)
                {
                    updateFields.Add($"{key} = NULL");
                }
            }

            // el valor \r\n\t\t\t es sólo para que al inspeccionar la query sea legible, no afecta a la operación
            string finalQuery = queryTemplate.Replace("#PARAMS#", string.Join(",\r\n\t\t\t\t", updateFields));
            changedFields.Add("@" + idField, patch.Id);

            var result = new Tuple<string, Dictionary<string, object>>(finalQuery, changedFields);

            return result;
        }

        public static object crearApiRespuesta(object result)
        {
            if (result == null)
            {
                return new RespuestaApi_DTO<Object>(null);
            }

            var tipo = result.GetType();
            var tipoGenerico = typeof(RespuestaApi_DTO<>).MakeGenericType(tipo);

            object respuesta;

            try
            {
                respuesta = Activator.CreateInstance(tipoGenerico, result);
            }
            catch (MissingMethodException)
            {
                respuesta = Activator.CreateInstance(tipoGenerico);
            }

            return respuesta;
        }
    }
}
