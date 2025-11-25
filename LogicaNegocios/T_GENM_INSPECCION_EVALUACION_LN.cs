using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_INSPECCION_EVALUACION_LN
    {
        public T_GENM_INSPECCION_EVALUACION prd_sel_inspeccion_eval(string Index)
        {
            return new T_GENM_INSPECCION_EVALUACION_DA().prd_sel_inspeccion_eval(Index);
        }
        public Dictionary<string, object> prd_inserta_insp_eval_prac(T_GENM_INSPECCION_EVALUACION o_Inspeccion_Eval)
        {
            return new T_GENM_INSPECCION_EVALUACION_DA().prd_inserta_insp_eval_prac(o_Inspeccion_Eval);
        }
    }
}
