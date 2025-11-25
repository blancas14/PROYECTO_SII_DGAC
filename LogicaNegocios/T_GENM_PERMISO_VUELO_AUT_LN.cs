using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GENM_PERMISO_VUELO_AUT_LN
    {
        public T_GENM_PERMISO_VUELO_AUT PRD_MSELECT_PERMISO_VUELO_AUT(T_GENM_PERMISO_VUELO_AUT o_GENM_PERMISO_VUELO_AUT)
        {
            return new T_GENM_PERMISO_VUELO_AUT_DA().PRD_MSELECT_PERMISO_VUELO_AUT(o_GENM_PERMISO_VUELO_AUT);
        }

        public BETramitePVN PRD_SELECT_TRAMITE_PVN(BETramitePVN o_GENM_PERMISO_VUELO_AUT)
        {
            return new T_GENM_PERMISO_VUELO_AUT_DA().PRD_SELECT_TRAMITE_PVN(o_GENM_PERMISO_VUELO_AUT);
        }

        public BETramitePVN PRD_SELECT_SOLICITUD_PV(BETramitePVN o_GENM_PERMISO_VUELO_AUT)
        {
            return new T_GENM_PERMISO_VUELO_AUT_DA().PRD_SELECT_SOLICITUD_PV(o_GENM_PERMISO_VUELO_AUT);
        }

        public BETramitePVN PRD_MSELECT_PASO_TRAMITE_PVN(BETramitePVN o_GENM_PERMISO_VUELO_AUT, string XID_PASO_PERMISO_AUT)
        {
            return new T_GENM_PERMISO_VUELO_AUT_DA().PRD_MSELECT_PASO_TRAMITE_PVN(o_GENM_PERMISO_VUELO_AUT, XID_PASO_PERMISO_AUT);
        }

        public List<BETramitePVN> prd_pag_bandeja_colaboradorPVN(int ID_USUARIO, string RAZON_SOCIAL, int page = 0, int pageSize = 10)
        {
            return new T_GENM_PERMISO_VUELO_AUT_DA().prd_pag_bandeja_colaboradorPVN(ID_USUARIO,RAZON_SOCIAL, page, pageSize);
        }

        public List<T_GENM_PASO_PERMISO_AUT> PRD_PAG_ACCIONES_SOLICITUD_AUT(string XID_PERMISO_VUELO_AUT, string CONT_PERMISO, int page = 0, int pageSize = 10)
        {
            return new T_GENM_PERMISO_VUELO_AUT_DA().PRD_PAG_ACCIONES_SOLICITUD_AUT(XID_PERMISO_VUELO_AUT, CONT_PERMISO, page, pageSize);
        }

        public Dictionary<string, object> PRD_INSERT_DET_PASO_OBS(T_GENM_PASO_PERMISO_AUT o_GENM_PASO_PERMISO_AUT, XElement xEleObservacion)
        {
            return new T_GENM_PERMISO_VUELO_AUT_DA().PRD_INSERT_DET_PASO_OBS(o_GENM_PASO_PERMISO_AUT, xEleObservacion);
        }
        /// <summary>
        /// PAGINA LOS CORREOS DEL SOLICITANTE
        /// </summary>
        /// <param name="XID_PERMISO_VUELO"></param>
        /// <returns></returns>
        public List<T_GENM_SOLICITANTE_PERMISO_AUT> PRD_PAG_EMAIL_SOLICITANTE_AUT(string XID_PERMISO_VUELO)
        {
            return new T_GENM_PERMISO_VUELO_AUT_DA().PRD_PAG_EMAIL_SOLICITANTE_AUT(XID_PERMISO_VUELO);
        }

        public Dictionary<string, object> PRD_ARCHIVE_PV(T_GENM_PERMISO_VUELO_AUT o_GENM_PERMISO_VUELO_AUT)
        {
            return new T_GENM_PERMISO_VUELO_AUT_DA().PRD_ARCHIVE_PV(o_GENM_PERMISO_VUELO_AUT);
        }

    }
}
