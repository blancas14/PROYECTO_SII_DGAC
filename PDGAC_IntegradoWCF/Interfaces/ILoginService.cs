using PDGAC_IntegradoWCF.Filters;
using PDGAC_IntegradoWCF.Models;
using PDGAC_IntegradoWCF.Utils;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace PDGAC_IntegradoWCF.Interfaces
{
    [ServiceContract]
    public interface ILoginService
    {
        [OperationContract]
        [WebInvoke(
            Method = "POST",
            UriTemplate = "login",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare
        )]
        StatusResponse Login(T_GENM_USUARIO_WCF o_GENM_USUARIO);

    }
}
