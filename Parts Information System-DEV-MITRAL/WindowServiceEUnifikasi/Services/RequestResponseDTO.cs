using System.Collections.Generic;
namespace WindowServiceEUnifikasi.Services
{
    public class RequestResponseDTO<T>
    {
        public string version { get; set; }
        public int statusCode { get; set; }
        public string message { get; set; }
        public bool isError { get; set; }
        public string responseException { get; set; }
        public List<T> result { get; set; }
    }

    public class RequestResponseData
    {
        public string status { get; set; }
        public string data { get; set; }
        public List<ResponseData> message { get; set; }
        
    }
    public class ResponseData
    {
        public string filename { get; set; }
        public string ObjectName { get; set; }
        public string url { get; set; }
    }
}
