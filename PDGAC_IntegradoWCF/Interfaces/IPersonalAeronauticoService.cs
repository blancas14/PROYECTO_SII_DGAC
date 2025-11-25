using Entidades;
using PDGAC_IntegradoWCF.DTO;
using PDGAC_IntegradoWCF.Models;
using PDGAC_IntegradoWCF.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace PDGAC_IntegradoWCF.Interfaces
{
    [ServiceContract]
    public interface IPersonalAeronauticoService
    {
        [OperationContract]
        [WebInvoke(
            Method = "POST",
            UriTemplate = "Login_Usuario_Personal_Aeronautico",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare
        )]
        StatusResponse<T_GENM_USUARIO_WCF> Login_Usuario_Personal_Aeronautico(V_LOGIN_USUARIO_PA_WCF v_Login_Usuario_Pa_Wcf);

        [OperationContract]
        [WebInvoke(
            Method = "POST",
            UriTemplate = "Validar_Personal_Aeronautico",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare
        )]
        StatusResponse<V_GET_PERSONAL_AERONAUTICO_WCF> Validar_Personal_Aeronautico(V_VALIDATE_PERSONAL_AERONAUTICO_WCF v_Validate_Personal_Aeronautico_Wcf);

        [OperationContract]
        [WebInvoke(
            Method = "POST",
            UriTemplate = "Insertar_Usuario_Personal_Aeronautico",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare
        )]
        StatusResponse Insertar_Usuario_Personal_Aeronautico(V_INSERT_USUARIO_PA_WCF v_Insert_Usuario_Pa_Wcf);

        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "Obtener_Personal_Aeronautico?XID_PERSONAL_AERONAUTICO={XID_PERSONAL_AERONAUTICO}",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        StatusResponse<V_GET_PERSONAL_AERONAUTICO_WCF> Obtener_Personal_Aeronautico(string XID_PERSONAL_AERONAUTICO);
    }

}
