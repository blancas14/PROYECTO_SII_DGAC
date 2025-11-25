using System.Net;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;
using System.ServiceModel.Web;

namespace PDGAC_IntegradoWCF.Utils
{
    [DataContract]
    public class AuthorizationInspector : IParameterInspector
    {
        public void AfterCall(string operationName, object[] outputs, object returnValue, object correlationState) 
        { 
        }

        public object BeforeCall(string operationName, object[] inputs)
        {
            var httpRequestProperty = (HttpRequestMessageProperty)OperationContext.Current.IncomingMessageProperties[HttpRequestMessageProperty.Name];
            var authorizationHeader = httpRequestProperty.Headers["Authorization"];
            var headers = httpRequestProperty.Headers;

            foreach (var header in headers.AllKeys)
            {
                if (!(header == "Authorization" || header == "Connection" || header == "Accept" || header == "Accept-Encoding" || header == "Cookie" || header == "Host" || header == "User-Agent" || header == "Postman-Token" || header == "Cache-Control" || header == "Content-Type" || header == "Content-Length" || header == "Request-Id" ))
                {
                    throw new WebFaultException(HttpStatusCode.BadRequest);
                }
            }

            if (string.IsNullOrEmpty(authorizationHeader) || !authorizationHeader.StartsWith("Bearer "))
                throw new WebFaultException(HttpStatusCode.Unauthorized);

            var token = authorizationHeader.Substring("Bearer ".Length);
            
            if (!TokenValidationHandler.ValidateToken(token))
                throw new WebFaultException(HttpStatusCode.Unauthorized);

            return null;
        }
    }
}