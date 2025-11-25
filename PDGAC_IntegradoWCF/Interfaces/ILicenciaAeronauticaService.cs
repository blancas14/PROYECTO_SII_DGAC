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
    public interface ILicenciaAeronauticaService
    {
        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "Ping",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]

        StatusResponse Ping();

        [OperationContract]
        [WebInvoke(
            Method = "POST",
            UriTemplate = "Login",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare
        )]
        StatusResponse Login(V_LOGIN_USUARIO_PA_WCF v_Login_Usuario_Pa_Wcf);

        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "GetPersonalAeronautico",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        V_GET_PERSONAL_AERONAUTICO_WCF GetPersonalAeronautico();

        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "SelectLicencia",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<V_GET_LICENCIA_WCF> SelectLicencia();

        [OperationContract]
        [WebInvoke(
            Method = "POST",
            UriTemplate = "Validate",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare
        )]
        StatusResponse<V_GET_LICENCIA_WCF> Validate(V_VALIDATE_USUARIO_PA_WCF v_Validate_Personal_Aeronautico_Wcf);

        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "SelectTipoLicencia",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<V_GET_TIPO_LICENCIA_WCF> SelectTipoLicencia();

        [OperationContract]
        [WebInvoke(
            Method = "POST",
            UriTemplate = "Insert",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare
        )]
        StatusResponse Insert(V_INSERT_USUARIO_PA_WCF v_Insert_Usuario_Pa_Wcf);

        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "SelectNivelOaci",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<V_GET_EVALUACION_LIC_WCF> SelectNivelOaci();

        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "GetRecordHora?XID_TIPO_FUNCION={XID_TIPO_FUNCION}",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        V_GET_RECORD_HORA_WCF GetRecordHora(string XID_TIPO_FUNCION);

        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "SelectReservaExamenPve?XSTART_DATE={XSTART_DATE}&XEND_DATE={XEND_DATE}",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<V_GET_RESERVA_EXAMEN_PVE_WCF> SelectReservaExamenPve(string XSTART_DATE, string XEND_DATE);

        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "GetResEvalExamen",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        V_GET_RES_EVAL_EXAMEN_WCF GetResEvalExamen();

        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "SelectVinculoLaboral",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<V_GET_VINCULO_LABORAL_PJ_PA_WCF> SelectVinculoLaboral();
    }

}
