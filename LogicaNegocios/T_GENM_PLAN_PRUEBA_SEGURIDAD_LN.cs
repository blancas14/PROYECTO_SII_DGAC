using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PLAN_PRUEBA_SEGURIDAD_LN
    {
        public List<T_GENM_PLAN_PRUEBA_SEGURIDAD> prd_pag_plan_prueba_seguridad(int Id_Coordinacion_Tecnica, int NumPag, int CantRegxPag)
        {
            return new T_GENM_PLAN_PRUEBA_SEGURIDAD_DA().prd_pag_plan_prueba_seguridad(Id_Coordinacion_Tecnica, NumPag, CantRegxPag);
        }
        public T_GENM_PLAN_PRUEBA_SEGURIDAD prd_det_plan_prueba_seguridad(T_GENM_PLAN_PRUEBA_SEGURIDAD o_Prueba_Seguridad)
        {
            return new T_GENM_PLAN_PRUEBA_SEGURIDAD_DA().prd_det_plan_prueba_seguridad(o_Prueba_Seguridad);
        }
        public Dictionary<string, object> prd_inserta_plan_prueba_seg(T_GENM_PLAN_PRUEBA_SEGURIDAD o_Prueba_Seguridad)
        {
            return new T_GENM_PLAN_PRUEBA_SEGURIDAD_DA().prd_inserta_plan_prueba_seg(o_Prueba_Seguridad);
        }
        public Dictionary<string, object> prd_update_plan_prueba_seg(T_GENM_PLAN_PRUEBA_SEGURIDAD o_Prueba_Seguridad)
        {
            return new T_GENM_PLAN_PRUEBA_SEGURIDAD_DA().prd_update_plan_prueba_seg(o_Prueba_Seguridad);
        }
        public T_GENM_PLAN_PRUEBA_SEGURIDAD prd_get_all_inspeccion_ps(T_GENM_PLAN_PRUEBA_SEGURIDAD o_Plan_PS)
        {
            return new T_GENM_PLAN_PRUEBA_SEGURIDAD_DA().prd_get_all_inspeccion_ps(o_Plan_PS);
        }
        public T_GENM_PLAN_PRUEBA_SEGURIDAD prd_rpt_plan_ps(T_GENM_PLAN_PRUEBA_SEGURIDAD o_Plan_PS)
        {
            return new T_GENM_PLAN_PRUEBA_SEGURIDAD_DA().prd_rpt_plan_ps(o_Plan_PS);
        }
        
    }
}
