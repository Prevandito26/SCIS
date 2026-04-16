using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowServiceEUnifikasi.Services.ExceptionHandler
{
    public class ResponseUnprocessableEntity
    {
        public int StatusCode { get; set; }
        public List<ValidationModelError> ValidationErrors { get; set; }
        public string StackTrace { get; set; }
        public string Message { get; set; }
    }
}
