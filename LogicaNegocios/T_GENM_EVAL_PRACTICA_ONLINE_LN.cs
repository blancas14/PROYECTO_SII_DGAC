using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_EVAL_PRACTICA_ONLINE_LN
    {
        public T_GENM_EVAL_PRACTICA_ONLINE prd_det_eval_practica_online(T_GENM_EVAL_PRACTICA_ONLINE o_GENM_EVAL_PRACTICA_ONLINE)
        {
            return new T_GENM_EVAL_PRACTICA_ONLINE_DA().prd_det_eval_practica_online(o_GENM_EVAL_PRACTICA_ONLINE);
        }
        public Dictionary<string, object> prd_update_est_solicitud(T_GENM_EVAL_PRACTICA_ONLINE o_EVAL_PRACTICA_ONLINE)
        {
            return new T_GENM_EVAL_PRACTICA_ONLINE_DA().prd_update_est_solicitud(o_EVAL_PRACTICA_ONLINE);
        }
        public T_GENM_EVAL_PRACTICA_ONLINE prd_RptConstanciaEvaluacion(T_GENM_EVAL_PRACTICA_ONLINE o_GENM_EVAL_PRACTICA_ONLINE)
        {
            return new T_GENM_EVAL_PRACTICA_ONLINE_DA().prd_RptConstanciaEvaluacion(o_GENM_EVAL_PRACTICA_ONLINE);
        }        
    }
}
