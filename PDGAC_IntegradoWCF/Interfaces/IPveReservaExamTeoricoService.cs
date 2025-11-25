using PDGAC_IntegradoWCF.DTO;
using PDGAC_IntegradoWCF.Models;
using PDGAC_IntegradoWCF.Utils;
using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace PDGAC_IntegradoWCF.Interfaces
{
    [ServiceContract]
    public interface IPveReservaExamTeoricoService
    {
        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "Listar_Evaluacion_Pve?XID_GRUPO_EVALUACION_PVE={XID_GRUPO_EVALUACION_PVE}",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<T_GEND_EVALUACION_PVE_WCF> Listar_Evaluacion_Pve(string XID_GRUPO_EVALUACION_PVE);

        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "Listar_Persona_Juridica",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<T_GENM_PERSONA_JURIDICA_WCF> Listar_Persona_Juridica();

        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "Listar_Tipo_Licencia",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<T_MAE_TIPO_LICENCIA_WCF> Listar_Tipo_Licencia();

        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "Listar_Programacion_Examen_Pve?XFECHA_DESDE={XFECHA_DESDE}&XFECHA_HASTA={XFECHA_HASTA}",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<string> Listar_Programacion_Examen_Pve(string XFECHA_DESDE, string XFECHA_HASTA);

        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "Listar_Turno_Examen_Pve?XFECHA_EVALUACION={XFECHA_EVALUACION}&XID_EVALUACION_PVE={XID_EVALUACION_PVE}",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<T_MAE_TURNO_EXAMEN_PVE_WCF> Listar_Turno_Examen_Pve(string XFECHA_EVALUACION, string XID_EVALUACION_PVE);

        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "Obtener_Usuario_Pve?ID_DOCUMENTO_TUPA={ID_DOCUMENTO_TUPA}&NUMERO_DOCUMENTO={NUMERO_DOCUMENTO}&APELLIDO_PATERNO={APELLIDO_PATERNO}&APELLIDO_MATERNO={APELLIDO_MATERNO}&NOMBRES={NOMBRES}&CORREO={CORREO}",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        T_GENM_USUARIO_PVE_WCF Obtener_Usuario_Pve(string ID_DOCUMENTO_TUPA, string NUMERO_DOCUMENTO, string APELLIDO_PATERNO, string APELLIDO_MATERNO, string NOMBRES, string CORREO);

        [OperationContract]
        [WebInvoke(
            Method = "POST",
            UriTemplate = "Insertar_Reserva_Examen_Pve",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare
        )]
        StatusResponse Insertar_Reserva_Examen_Pve(V_SAVE_RESERVA_EXAMEN_PVE_WCF o_Genm_Reserva_Examen_Pve_Wcf);

        [OperationContract]
        [WebInvoke(
            Method = "POST",
            UriTemplate = "Update_Reserva_Examen_Pve",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare
        )]
        StatusResponse Update_Reserva_Examen_Pve(V_UPDATE_RESERVA_EXAMEN_PVE_WCF v_Update_Reserva_Examen_Pve_Wcf);
    }
}
