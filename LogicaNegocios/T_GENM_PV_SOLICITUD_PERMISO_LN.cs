using AccesoDatos;
using Entidades;
using System.Collections.Generic;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GENM_PV_SOLICITUD_PERMISO_LN
    {
        public Dictionary<string, object> Prd_Insertar_PV_WCF(T_GENM_PV_SOLICITUD_PERMISO_VUELO o_GENM_SOLICITUD_PERMISO_VUELO, T_GEND_PV_FILE_SOLICITUD_PERM o_GEND_PV_FILE_SOLICITUD_PERM , XElement xEleInformacionVuelo, XElement xEleAeronave, XElement xEleTripulacion)
        {
            return new T_GENM_PV_SOLICITUD_PERMISO_DA().Prd_Insertar_PV_WCF(o_GENM_SOLICITUD_PERMISO_VUELO, o_GEND_PV_FILE_SOLICITUD_PERM, xEleInformacionVuelo, xEleAeronave, xEleTripulacion);
        }
        public T_GENM_PV_SOLICITUD_PERMISO_VUELO Prd_Obtener_PV_WCF(string permisoVuelo, string usuarioSIIDGAC)
        {
            return new T_GENM_PV_SOLICITUD_PERMISO_DA().Prd_Obtener_PV_WCF(permisoVuelo, usuarioSIIDGAC);
        }
        public T_GENM_PV_SOLICITUD_PERMISO Prd_Obtener_PV_Admin(string permisoVuelo)
        {
            return new T_GENM_PV_SOLICITUD_PERMISO_DA().Prd_Obtener_PV_Admin(permisoVuelo);
        }
        public T_GENM_PV_SOLICITUD_PERMISO Prd_Obtener_Solicitud_PV(T_GENM_PV_SOLICITUD_PERMISO o_GENM_SOL_PERMIS_INTERNACI_PV)
        {
            return new T_GENM_PV_SOLICITUD_PERMISO_DA().Prd_Obtener_Solicitud_PV(o_GENM_SOL_PERMIS_INTERNACI_PV);
        }
        public List<T_GENM_PV_PASO_SOLICITUD_PERM> Prd_Obtener_Acciones_Solicitud_PV(string XID_PV_SOLICITUD_PERMISO, int page, int pageSize)
        {
            return new T_GENM_PV_SOLICITUD_PERMISO_DA().Prd_Obtener_Acciones_Solicitud_PV(XID_PV_SOLICITUD_PERMISO, page, pageSize);
        }
        public Dictionary<string, object> Prd_Insertar_Detalle_Paso_Observacion_PV(T_GENM_PV_PASO_SOLICITUD_PERM o_GENM_PV_PASO_SOLICITUD_PERM, XElement xEleObservacion)
        {
            return new T_GENM_PV_SOLICITUD_PERMISO_DA().Prd_Insertar_Detalle_Paso_Observacion_PV(o_GENM_PV_PASO_SOLICITUD_PERM, xEleObservacion);
        }
        public Dictionary<string, object> Prd_Archivar_PVI(T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO)
        {
            return new T_GENM_PV_SOLICITUD_PERMISO_DA().Prd_Archivar_PVI(o_GENM_PV_SOLICITUD_PERMISO);
        }
        public Dictionary<string, object> Prd_Archivar_Operador(T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO)
        {
            return new T_GENM_PV_SOLICITUD_PERMISO_DA().Prd_Archivar_Operador(o_GENM_PV_SOLICITUD_PERMISO);
        }
        public Dictionary<string, object> Prd_Archivar_Corpac(T_GENM_PV_SOLICITUD_PERMISO o_GENM_PV_SOLICITUD_PERMISO)
        {
            return new T_GENM_PV_SOLICITUD_PERMISO_DA().Prd_Archivar_Corpac(o_GENM_PV_SOLICITUD_PERMISO);
        }
        public List<BETramitePVN> Prd_Lista_Permiso_Vuelo_Operador(string NRO_PV, string TIPO_AUTORIZACION, string NRO_TRAMITE, int page = 0, int pageSize = 10, int TipoAmbito = 0, string flgArchivado = "0")
        {
            return new T_GENM_PV_SOLICITUD_PERMISO_DA().Prd_Lista_Permiso_Vuelo_Operador(NRO_PV, TIPO_AUTORIZACION, NRO_TRAMITE, page, pageSize, TipoAmbito, flgArchivado);
        }
        public List<BETramitePVN> Prd_Lista_Permiso_Vuelo_Corpac(string NRO_PV, string TIPO_AUTORIZACION, string NRO_TRAMITE, int page = 0, int pageSize = 10, int TipoAmbito = 0, string flgArchivado = "0")
        {
            return new T_GENM_PV_SOLICITUD_PERMISO_DA().Prd_Lista_Permiso_Vuelo_Corpac(NRO_PV, TIPO_AUTORIZACION, NRO_TRAMITE, page, pageSize, TipoAmbito, flgArchivado);
        }
    }
}
