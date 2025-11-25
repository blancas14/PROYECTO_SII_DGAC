using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_COMPO_CORRECTIVA_IDS_LN
    {
        public Dictionary<string, object> prd_inserta_comp_correct_ids(T_GENM_COMPO_CORRECTIVA_IDS o_T_GENM_COMPO_CORRECTIVA_IDS)
        {
            return new T_GENM_COMPO_CORRECTIVA_IDS_DA().prd_inserta_comp_correct_ids(o_T_GENM_COMPO_CORRECTIVA_IDS);
        }
        public List<T_GENM_COMPO_CORRECTIVA_IDS> prd_sel_comp_correctiva_ids(string Index)
        {
            return new T_GENM_COMPO_CORRECTIVA_IDS_DA().prd_sel_comp_correctiva_ids(Index);
        }
        public Dictionary<string, object> prd_update_comp_correct_ids(T_GENM_COMPO_CORRECTIVA_IDS o_T_GENM_COMPO_CORRECTIVA_IDS)
        {
            return new T_GENM_COMPO_CORRECTIVA_IDS_DA().prd_update_comp_correct_ids(o_T_GENM_COMPO_CORRECTIVA_IDS);
        }
        public Dictionary<string, object> prd_delete_comp_correct_ids(T_GENM_COMPO_CORRECTIVA_IDS o_T_GENM_COMPO_CORRECTIVA_IDS)
        {
            return new T_GENM_COMPO_CORRECTIVA_IDS_DA().prd_delete_comp_correct_ids(o_T_GENM_COMPO_CORRECTIVA_IDS);
        }
    }
}
