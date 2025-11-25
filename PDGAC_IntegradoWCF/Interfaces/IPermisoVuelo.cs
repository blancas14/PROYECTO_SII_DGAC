
using PDGAC_IntegradoWCF.Models;
using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace PDGAC_IntegradoWCF.Interfaces
{
    [ServiceContract]
    public interface IPermisoVuelo
    {
        #region "Listado de Paises"
        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "listarPais",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<T_GENM_PAIS_WCF> Prd_Obtener_Lista_Pais();
        #endregion

        #region "Listado de Nacionalidades"
        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "listarNacionalidad",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<T_MAE_NACIONALIDAD_WCF> Prd_Obtener_Lista_Nacionalidad();
        #endregion

        #region "Listado de Tipo de Licencias"
        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "listarTipoLicencia",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<T_MAE_TIPO_LICENCIA_WCF> Prd_Obtener_Lista_Tipo_Licencia();
        #endregion

        #region "Listado de Tipo de Tripulantes"
        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "listarTipoTripulante",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<T_MAE_TIPO_FUNCION_WCF> Prd_Obtener_Lista_Tipo_Tripulante();
        #endregion

        #region "Listado de Designadores OACI"
        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "listarDesignadorOACI?tipoBusqueda={tipoBusqueda}",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<T_MAE_AERODROMO_WCF> Prd_Obtener_Lista_Designador_OACI(string tipoBusqueda);
        #endregion

        #region "Listado de Tipo de Ambito de Permiso"
        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "listarAmbito",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<T_MAE_PV_TIPO_AMBITO_WCF> Prd_Obtener_Lista_Ambito();
        #endregion

        #region "Listado de Tipo de Permisos"
        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "obtenerMotivoPermiso?idPvPermisoAmbito={idPvPermisoAmbito}",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<T_GEND_PV_MOT_VUE_X_PER_AMB_WCF> Prd_Obtener_Motivo_Permiso(string idPvPermisoAmbito);
        #endregion

        #region "Obtener los tipos de aeronave de un determinado usuario"
        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "obtenerInfoTipoAeronave?usuarioSiidgac={usuarioSiidgac}&idioma={idioma}",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<T_MAE_MODELO_TIPO_AERONAVE_PA_WCF> Prd_Obtener_Info_Tipo_Aeronave(string usuarioSIIDGAC, string idioma);
        #endregion

        #region "Obtener lista de aeronaves acorde al tipo de aeronave"
        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "obtenerInfoListaAeronave?idModeloTipoAeronavePa={idModeloTipoAeronavePa}&usuarioSiidgac={usuarioSiidgac}&fechaPermisoInicio={fechaPermisoInicio}&fechaPermisoFin={fechaPermisoFin}",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<T_GENM_PV_PREVALIDAR_AERONAVE_WCF> Prd_Obtener_Info_Lista_Aeronave(string idModeloTipoAeronavePa, string usuarioSIIDGAC, string fechaPermisoInicio, string fechaPermisoFin);
        #endregion
        
        #region "Obtener información de una aeronave"
        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "obtenerInfoAeronave?matricula={matricula}&usuarioSiidgac={usuarioSiidgac}&fechaPermisoInicio={fechaPermisoInicio}&fechaPermisoFin={fechaPermisoFin}",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        T_GENM_PV_PREVALIDAR_AERONAVE_WCF Prd_Obtener_Info_Aeronave(string matricula, string usuarioSIIDGAC, string fechaPermisoInicio, string fechaPermisoFin);
        #endregion

        #region "Obtener los tipos de licencia de un determinado usuario"
        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "obtenerInfoTipoLicencia?usuarioSiidgac={usuarioSiidgac}&idioma={idioma}",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<T_MAE_TIPO_LICENCIA_WCF> Prd_Obtener_Info_Tipo_Licencia(string usuarioSIIDGAC, string idioma);
        #endregion

        #region "Obtener lista de tripulantes acorde al tipo de licencia"
        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "obtenerInfoListaTripulante?idTipoLicencia={idTipoLicencia}&usuarioSiidgac={usuarioSiidgac}&fechaPermisoInicio={fechaPermisoInicio}&fechaPermisoFin={fechaPermisoFin}",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        List<T_GENM_PV_PREVALIDAR_TRIPU_WCF> Prd_Obtener_Info_Lista_Tripulante(string idTipoLicencia, string usuarioSIIDGAC, string fechaPermisoInicio, string fechaPermisoFin);
        #endregion

        #region "Obtener información de un tripulante en base a su pais, tipo de licencia y numero de licencia"
        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "obtenerInfoTripulanteLicencia?idPaisEmision={idPaisEmision}&idTipoLicencia={idTipoLicencia}&numeroLicencia={numeroLicencia}&usuarioSiidgac={usuarioSiidgac}&fechaPermisoInicio={fechaPermisoInicio}&fechaPermisoFin={fechaPermisoFin}",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        T_GENM_PV_PREVALIDAR_TRIPU_WCF Prd_Obtener_Info_Tripulante_Por_Numero_Licencia(string idPaisEmision, string idTipoLicencia, string numeroLicencia, string usuarioSIIDGAC, string fechaPermisoInicio, string fechaPermisoFin);
        #endregion

        #region "Obtener información de un tripulante por sus nombres y apellidos"
        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "obtenerInfoTripulanteNombre?nombre={nombre}&apellidoPaterno={apellidoPaterno}&apellidoMaterno={apellidoMaterno}&usuarioSiidgac={usuarioSiidgac}&fechaPermisoInicio={fechaPermisoInicio}&fechaPermisoFin={fechaPermisoFin}",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        T_GENM_PV_PREVALIDAR_TRIPU_WCF Prd_Obtener_Info_Tripulante_Por_Nombre(string nombre, string apellidoPaterno, string apellidoMaterno, string usuarioSIIDGAC, string fechaPermisoInicio, string fechaPermisoFin);
        #endregion

        #region "Obtener información de una licencia"
        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "obtenerInfoLicenciaPA?tipoDocumento={tipoDocumento}&nroLicencia={nroLicencia}",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        T_GENM_PERSONAL_AERONAUTICO_WCF Prd_Obtener_Info_Licencia_Personal_Aeronautico(string tipoDocumento, string nroLicencia);
        #endregion

        #region "Insertar Permiso de Vuelo"
        [OperationContract]
        [WebInvoke(
            Method = "POST",
            UriTemplate = "registrarPV",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare
        )]
        T_GENM_RESPUESTA_WCF Prd_Insertar_PV(T_GENM_PV_SOLICITUD_PERMISO_VUELO_WCF o_GENM_PERMISO_VUELO);
        #endregion

        #region "Obtener Permiso de Vuelo Internacional"
        [OperationContract]
        [WebInvoke(
            Method = "GET",
            UriTemplate = "obtenerPV?permisoVuelo={permisoVuelo}&usuarioSiidgac={usuarioSiidgac}",
            RequestFormat = WebMessageFormat.Json,
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.WrappedRequest
        )]
        T_GENM_PV_SOLICITUD_PERMISO_VUELO_WCF Prd_Obtener_PV(string permisoVuelo, string usuarioSIIDGAC);
        #endregion
    }
}
