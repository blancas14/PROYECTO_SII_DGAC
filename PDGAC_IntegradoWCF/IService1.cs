using Entidades;
using PDGAC_IntegradoWCF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace PDGAC_IntegradoWCF
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract]
    public interface IService1
    {

        #region "Listar Prueba"
        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "listarPrueba",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<T_GENM_INSPECCION_LISTA_WCF> prd_select_prueba();

        #endregion

        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "listarPersonalAeronautico?numeroDocumento={numeroDocumento}",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        T_VIEW_PERSONAL_AERONAUTICO_WCF prd_view_personal_aeronautico(string numeroDocumento);

        #region "Insertar Compentencia Linguistica"
        [OperationContract]
        [WebInvoke(
            Method = "POST",
            UriTemplate = "insertaEvaluacion",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare
        )]
        T_GENM_RESPUESTA_WCF prd_inserta_evaluacion(T_GENM_EVALUACION_LIC_WCF o_TGENM_EVALUACION_LIC);
        #endregion

    }

}
