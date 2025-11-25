using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PLAN_MEDICO_LN
    {
        public List<T_GENM_PLAN_MEDICO> prd_pag_plan_medico(int Id_Coordinacion_Tecnica, int NumPag, int CantRegxPag)
        {
            return new T_GENM_PLAN_MEDICO_DA().prd_pag_plan_medico(Id_Coordinacion_Tecnica, NumPag, CantRegxPag);
        }
        public T_GENM_PLAN_MEDICO prd_det_plan_medico(T_GENM_PLAN_MEDICO o_Plan_Medico)
        {
            return new T_GENM_PLAN_MEDICO_DA().prd_det_plan_medico(o_Plan_Medico);
        }
        public Dictionary<string, object> prd_inserta_plan_medico(T_GENM_PLAN_MEDICO o_Plan_Medico)
        {
            return new T_GENM_PLAN_MEDICO_DA().prd_inserta_plan_medico(o_Plan_Medico);
        }
        public Dictionary<string, object> prd_update_plan_medico(T_GENM_PLAN_MEDICO o_Plan_Medico)
        {
            return new T_GENM_PLAN_MEDICO_DA().prd_update_plan_medico(o_Plan_Medico);
        }
        public T_GENM_PLAN_MEDICO prd_rpt_plan_medico(T_GENM_PLAN_MEDICO o_Plan_Medico)
        {
            return new T_GENM_PLAN_MEDICO_DA().prd_rpt_plan_medico(o_Plan_Medico);
        }
        public T_GENM_PLAN_MEDICO prd_rpt_discrepancia_medico(T_GENM_PLAN_MEDICO o_Plan_Medico)
        {
            return new T_GENM_PLAN_MEDICO_DA().prd_rpt_discrepancia_medico(o_Plan_Medico);
        }
        /*
        public T_GENM_PLAN_MEDICO prd_get_all_inspeccion_ps(T_GENM_PLAN_MEDICO o_Plan_PS)
        {
            return new T_GENM_PLAN_PRUEBA_SEGURIDAD_DA().prd_get_all_inspeccion_ps(o_Plan_PS);
        }
        public T_GENM_PLAN_MEDICO prd_rpt_plan_ps(T_GENM_PLAN_MEDICO o_Plan_PS)
        {
            return new T_GENM_PLAN_PRUEBA_SEGURIDAD_DA().prd_rpt_plan_ps(o_Plan_PS);
        }*/
    }
}
