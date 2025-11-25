using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_CONTADOR_PLAN_VIGILANCIA_LN
    {
        public List<T_MAE_CONTADOR_PLAN_VIGILANCIA> prd_select_main_pv()
        {
            return new T_MAE_CONTADOR_PLAN_VIGILANCIA_DA().prd_select_main_pv();
        }
        public T_MAE_CONTADOR_PLAN_VIGILANCIA prd_get_main_pv(string Index)
        {
            return new T_MAE_CONTADOR_PLAN_VIGILANCIA_DA().prd_get_main_pv(Index);
        }
        public Dictionary<string, object> prd_inserta_main_pv(T_MAE_CONTADOR_PLAN_VIGILANCIA o_MAE_CONTADOR)
        {
            return new T_MAE_CONTADOR_PLAN_VIGILANCIA_DA().prd_inserta_main_pv(o_MAE_CONTADOR);
        }
        public Dictionary<string, object> prd_actualiza_main_pv(T_MAE_CONTADOR_PLAN_VIGILANCIA o_MAE_CONTADOR)
        {
            return new T_MAE_CONTADOR_PLAN_VIGILANCIA_DA().prd_actualiza_main_pv(o_MAE_CONTADOR);
        }
    }
}
