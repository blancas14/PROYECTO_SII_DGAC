using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_INICIO_LV_LN
    {
        public List<T_MAE_INICIO_LV> prd_select_inicio_lv()
        {
            return new T_MAE_INICIO_LV_DA().prd_select_inicio_lv();
        }
        public T_MAE_INICIO_LV prd_get_inicio_lv(string Index)
        {
            return new T_MAE_INICIO_LV_DA().prd_get_inicio_lv(Index);
        }
        public Dictionary<string, object> prd_update_inicio_lv(T_MAE_INICIO_LV o_MAE_INICIO_LV)
        {
            return new T_MAE_INICIO_LV_DA().prd_update_inicio_lv(o_MAE_INICIO_LV);
        }
    }
}
