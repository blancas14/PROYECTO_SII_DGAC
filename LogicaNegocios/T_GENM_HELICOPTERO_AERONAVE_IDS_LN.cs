using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_HELICOPTERO_AERONAVE_IDS_LN
    {
        public List<T_GENM_HELICOPTERO_AERONAVE_IDS> prd_select_helicoptero_pa(string XAERONAVE_PA)
        {
            return new T_GENM_HELICOPTERO_AERONAVE_IDS_DA().prd_select_helicoptero_pa(XAERONAVE_PA);
        }
        public Dictionary<string, object> prd_inserta_helicop_aero_ids(T_GENM_HELICOPTERO_AERONAVE_IDS o_T_GENM_HELICOPTERO_AERONAVE_IDS)
        {
            return new T_GENM_HELICOPTERO_AERONAVE_IDS_DA().prd_inserta_helicop_aero_ids(o_T_GENM_HELICOPTERO_AERONAVE_IDS);
        }
        public List<T_GENM_HELICOPTERO_AERONAVE_IDS> prd_select_helicoptero_ids(string XAERONAVE_PA)
        {
            return new T_GENM_HELICOPTERO_AERONAVE_IDS_DA().prd_select_helicoptero_ids(XAERONAVE_PA);
        }
        public Dictionary<string, object> prd_update_helicop_aero_ids(T_GENM_HELICOPTERO_AERONAVE_IDS o_T_GENM_HELICOPTERO_AERONAVE_IDS)
        {
            return new T_GENM_HELICOPTERO_AERONAVE_IDS_DA().prd_update_helicop_aero_ids(o_T_GENM_HELICOPTERO_AERONAVE_IDS);
        }
        public Dictionary<string, object> prd_delete_helicop_aero_ids(T_GENM_HELICOPTERO_AERONAVE_IDS o_T_GENM_HELICOPTERO_AERONAVE_IDS)
        {
            return new T_GENM_HELICOPTERO_AERONAVE_IDS_DA().prd_delete_helicop_aero_ids(o_T_GENM_HELICOPTERO_AERONAVE_IDS);
        }
    }
}
