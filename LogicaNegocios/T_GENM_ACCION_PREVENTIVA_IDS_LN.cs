using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_ACCION_PREVENTIVA_IDS_LN
    {
        public Dictionary<string, object> prd_inserta_preventiva_ids(T_GENM_ACCION_PREVENTIVA_IDS o_T_GENM_ACCION_PREVENTIVA_IDS)
        {
            return new T_GENM_ACCION_PREVENTIVA_IDS_DA().prd_inserta_preventiva_ids(o_T_GENM_ACCION_PREVENTIVA_IDS);
        }
        public Dictionary<string, object> prd_update_preventiva_ids(T_GENM_ACCION_PREVENTIVA_IDS o_T_GENM_ACCION_PREVENTIVA_IDS)
        {
            return new T_GENM_ACCION_PREVENTIVA_IDS_DA().prd_update_preventiva_ids(o_T_GENM_ACCION_PREVENTIVA_IDS);
        }
    }
}
