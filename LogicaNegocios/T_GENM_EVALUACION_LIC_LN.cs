using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_EVALUACION_LIC_LN
    {
        public Dictionary<string, object> prd_inserta_eval_lic(T_GENM_EVALUACION_LIC o_TGENM_EVALUACION_LIC)
        {
            return new T_GENM_EVALUACION_LIC_DA().prd_inserta_eval_lic(o_TGENM_EVALUACION_LIC);
        }
        public Dictionary<string, object> prd_actualiza_eval_lic(T_GENM_EVALUACION_LIC o_TGENM_EVALUACION_LIC)
        {
            return new T_GENM_EVALUACION_LIC_DA().prd_actualiza_eval_lic(o_TGENM_EVALUACION_LIC);
        }
        public T_GENM_EVALUACION_LIC prd_det_evaluacion_lic(T_GENM_EVALUACION_LIC o_T_GENM_EVALUACION_LIC)
        {
            return new T_GENM_EVALUACION_LIC_DA().prd_det_evaluacion_lic(o_T_GENM_EVALUACION_LIC);
        }
        public List<T_GENM_EVALUACION_LIC> prd_sel_pag_Evaluacion(string Id_Licencia)
        {
            return new T_GENM_EVALUACION_LIC_DA().prd_sel_pag_Evaluacion(Id_Licencia);
        }
        public Dictionary<string, object> prd_inserta_evaluacion(T_GENM_EVALUACION_LIC o_TGENM_EVALUACION_LIC)
        {
            return new T_GENM_EVALUACION_LIC_DA().prd_inserta_evaluacion(o_TGENM_EVALUACION_LIC);
        }
        public T_GENM_EVALUACION_LIC prd_det_Evaluacion(T_GENM_EVALUACION_LIC o_T_GENM_EVALUACION_LIC)
        {
            return new T_GENM_EVALUACION_LIC_DA().prd_det_Evaluacion(o_T_GENM_EVALUACION_LIC);
        }
        public Dictionary<string, object> prd_act_Evaluacion(T_GENM_EVALUACION_LIC o_TGENM_EVALUACION_LIC)
        {
            return new T_GENM_EVALUACION_LIC_DA().prd_act_Evaluacion(o_TGENM_EVALUACION_LIC);
        }
        public Dictionary<string, object> prd_his_fecha_prorroga(T_GENM_EVALUACION_LIC o_TGENM_EVALUACION_LIC)
        {
            return new T_GENM_EVALUACION_LIC_DA().prd_his_fecha_prorroga(o_TGENM_EVALUACION_LIC);
        }
        public Dictionary<string, object> prd_inserta_evaluacion_wcf(T_GENM_EVALUACION_LIC o_TGENM_EVALUACION_LIC)
        {
            return new T_GENM_EVALUACION_LIC_DA().prd_inserta_evaluacion_wcf(o_TGENM_EVALUACION_LIC);
        }
    }
}
