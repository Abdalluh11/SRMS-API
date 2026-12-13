using Microsoft.Extensions.Localization;
using SRMS.Core.Resources;
using System.Net;

namespace SRMS.Core.Bases
{
    public class ResponseHandler(IStringLocalizer<SharedResources> stringLocalizer)
    {
        private readonly IStringLocalizer<SharedResources> _stringLocalizer = stringLocalizer;

        public Response<T> Deleted<T>(string Message = " ")
        {
            List<T> list = new List<T>();
            return new Response<T>()
            {
                Data = list,
                StatusCode = HttpStatusCode.OK,
                Succeeded = true,
                Message = Message == string.Empty ? _stringLocalizer[SharedResourcesKeys.Deleted] : Message
            };
        }

        public Response<T> Success<T>(List<T> entity, object? Meta = null)
        {
            return new Response<T>()
            {
                Data = entity,
                StatusCode = HttpStatusCode.OK,
                Succeeded = true,
                Message = _stringLocalizer[SharedResourcesKeys.Success],
                Meta = Meta
            };
        }

        public Response<T> Unauthorized<T>(string Message = " ")
        {
            return new Response<T>()
            {
                StatusCode = HttpStatusCode.Unauthorized,
                Succeeded = true,
                Message = Message == string.Empty ? _stringLocalizer[SharedResourcesKeys.UnAuthorized] : Message
            };
        }

        public Response<T> BadRequest<T>(string Message = " ")
        {
            return new Response<T>()
            {
                StatusCode = HttpStatusCode.BadRequest,
                Succeeded = false,
                Message = Message == string.Empty ? _stringLocalizer[SharedResourcesKeys.BadRequest] : Message
            };
        }

        public Response<T> Conflict<T>(string Message)
        {
            return new Response<T>()
            {
                StatusCode = HttpStatusCode.Conflict,
                Succeeded = false,
                Message = Message
            };
        }

        public Response<T> UnprocessableEntity<T>(string Message = " ")
        {
            return new Response<T>()
            {
                StatusCode = HttpStatusCode.UnprocessableEntity,
                Succeeded = false,
                Message = Message == string.Empty ? _stringLocalizer[SharedResourcesKeys.UnprocessableEntity] : Message
            };
        }

        public Response<T> NotFound<T>(string message = " ")
        {
            return new Response<T>()
            {
                StatusCode = HttpStatusCode.NotFound,
                Succeeded = false,
                Message = message == string.Empty ? _stringLocalizer[SharedResourcesKeys.NotFound] : message
            };
        }

        public Response<T> Created<T>(List<T> entity, object? Meta = null)
        {
            return new Response<T>()
            {
                Data = entity,
                StatusCode = HttpStatusCode.Created,
                Succeeded = true,
                Message = _stringLocalizer[SharedResourcesKeys.Created],
                Meta = Meta
            };
        }

        public Response<T> Updated<T>(string Message = " ")
        {
            List<T> entity = new List<T>();
            return new Response<T>()
            {
                Data = entity,
                StatusCode = HttpStatusCode.OK,
                Succeeded = true,
                Message = Message == " " ? _stringLocalizer[SharedResourcesKeys.Success] : Message
            };
        }

        protected string Localize(string key)
        {
            return _stringLocalizer[key].Value;
        }
    }
}
