using System.Net;

namespace SRMS.Core.Bases
{
    public class Response<T>
    {
        public Response()
        {
        }

        public Response(List<T> data, bool succeeded, string? message = null)
        {
            Succeeded = succeeded;
            Message = message;
            Data = data;
        }



        public HttpStatusCode StatusCode { get; set; }
        public object? Meta { get; set; }

        public bool Succeeded { get; set; }
        public string? Message { get; set; }
        public List<string>? Errors { get; set; }
        //public Dictionary<string, List<string>> ErrorsBag { get; set; }
        public List<T>? Data { get; set; }
    }
}
