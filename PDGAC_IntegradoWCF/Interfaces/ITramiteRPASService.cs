using PDGAC_IntegradoWCF.DTO;
using PDGAC_IntegradoWCF.Models;
using PDGAC_IntegradoWCF.Utils;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace PDGAC_IntegradoWCF.Interfaces
{
    [ServiceContract]
    public interface ITramiteRPASService
    {
        [OperationContract]
        [WebInvoke(
            Method = "POST",
            UriTemplate = "Start_Transaction_Rpas",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare
        )]
        StatusResponse<T_GENM_TRANSACCION_RPAS_WCF> Start_Transaction_Rpas(V_START_TRANSACCION_RPAS_WCF v_Start_Transaccion_Rpas_Wcf);

        [OperationContract]
        [WebInvoke(
            Method = "POST",
            UriTemplate = "End_Transaction_Rpas",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare
        )]
        StatusResponse End_Transaction_Rpas(V_END_TRANSACCION_RPAS_WCF v_End_Transaccion_Rpas_Wcf);

        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "Ping",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare
        )]
        StatusResponse Ping();
    }
}
