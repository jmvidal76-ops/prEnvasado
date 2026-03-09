using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MSM_EnvasadoAPI.Models.General
{
    public class RespuestaApi_DTO<T>
    {
        public T Data { get; set; }
        public string Message { get; set; }
        public Exception Exception { get; set; }

        public RespuestaApi_DTO(T data)
        {
            Data = data;
        }

        public RespuestaApi_DTO(Exception ex)
        {
            Exception = ex;
        }
    }
}
