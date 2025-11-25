using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CERTIF_REUNIONES_LN
    {
        public Dictionary<string, object> prd_inserta_Reunion(T_GENM_CERTIF_REUNIONES objActividad)
        {
            return new T_GENM_CERTIF_REUNIONES_DA().prd_inserta_Reunion(objActividad);
        }
        public List<T_GENM_CERTIF_REUNIONES> prd_sel_pag_actividades(string xId_Proceso, int page = 0, int pageSize = 10)
        {
            return new T_GENM_CERTIF_REUNIONES_DA().prd_sel_pag_actividades(xId_Proceso, page, pageSize);
        }
        public T_GENM_CERTIF_REUNIONES prd_Selec_Reunion(string xid_reunion)
        {
            return new T_GENM_CERTIF_REUNIONES_DA().prd_Selec_Reunion(xid_reunion);
        }
        public Dictionary<string, object> prd_update_Reunion(T_GENM_CERTIF_REUNIONES objActividad)
        {
            return new T_GENM_CERTIF_REUNIONES_DA().prd_update_Reunion(objActividad);
        }
        public List<T_GENM_CERTIF_REUNIONES> prd_sel_pag_Hactividades(string xid_certificacion, string xid_Fase, int page = 0, int pageSize = 10)
        {
            return new T_GENM_CERTIF_REUNIONES_DA().prd_sel_pag_Hactividades(xid_certificacion, xid_Fase, page, pageSize);
        }

    }
}
