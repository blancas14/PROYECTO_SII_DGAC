using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_ACCION_CORRECTIVA_IDS_LN
    {
        public Dictionary<string, object> prd_inserta_correctiva_ids(T_GENM_ACCION_CORRECTIVA_IDS o_T_GENM_ACCION_CORRECTIVA_IDS)
        {
            return new T_GENM_ACCION_CORRECTIVA_IDS_DA().prd_inserta_correctiva_ids(o_T_GENM_ACCION_CORRECTIVA_IDS);
        }
        public Dictionary<string, object> prd_update_correctiva_ids(T_GENM_ACCION_CORRECTIVA_IDS o_T_GENM_ACCION_CORRECTIVA_IDS)
        {
            return new T_GENM_ACCION_CORRECTIVA_IDS_DA().prd_update_correctiva_ids(o_T_GENM_ACCION_CORRECTIVA_IDS);
        }
        public Dictionary<string, object> prd_inserta_archivo_correc_ids(T_GENM_ACCION_CORRECTIVA_IDS o_T_GENM_ACCION_CORRECTIVA_IDS)
        {
            return new T_GENM_ACCION_CORRECTIVA_IDS_DA().prd_inserta_archivo_correc_ids(o_T_GENM_ACCION_CORRECTIVA_IDS);
        }
    }
}
