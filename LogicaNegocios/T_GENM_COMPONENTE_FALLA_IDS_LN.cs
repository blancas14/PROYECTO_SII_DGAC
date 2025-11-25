using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_COMPONENTE_FALLA_IDS_LN
    {
        public Dictionary<string, object> prd_inserta_comp_falla_ids(T_GENM_COMPONENTE_FALLA_IDS o_T_GENM_COMPONENTE_FALLA_IDS)
        {
            return new T_GENM_COMPONENTE_FALLA_IDS_DA().prd_inserta_comp_falla_ids(o_T_GENM_COMPONENTE_FALLA_IDS);
        }
        public List<T_GENM_COMPONENTE_FALLA_IDS> prd_select_componente_ids(string Index)
        {
            return new T_GENM_COMPONENTE_FALLA_IDS_DA().prd_select_componente_ids(Index);
        }
        public Dictionary<string, object> prd_update_comp_falla_ids(T_GENM_COMPONENTE_FALLA_IDS o_T_GENM_COMPONENTE_FALLA_IDS)
        {
            return new T_GENM_COMPONENTE_FALLA_IDS_DA().prd_update_comp_falla_ids(o_T_GENM_COMPONENTE_FALLA_IDS);
        }
        public Dictionary<string, object> prd_delete_comp_falla_ids(T_GENM_COMPONENTE_FALLA_IDS o_T_GENM_COMPONENTE_FALLA_IDS)
        {
            return new T_GENM_COMPONENTE_FALLA_IDS_DA().prd_delete_comp_falla_ids(o_T_GENM_COMPONENTE_FALLA_IDS);
        }
        public Dictionary<string, object> prd_inserta_archivo_falla_ids(T_GENM_COMPONENTE_FALLA_IDS o_T_GENM_COMPONENTE_FALLA_IDS)
        {
            return new T_GENM_COMPONENTE_FALLA_IDS_DA().prd_inserta_archivo_falla_ids(o_T_GENM_COMPONENTE_FALLA_IDS);
        }

    }
}
