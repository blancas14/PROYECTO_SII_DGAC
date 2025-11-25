using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_UMBRAL_LV_LN
    {
        public T_MAE_UMBRAL_LV prd_get_umbral(string Index)
        {
            return new T_MAE_UMBRAL_LV_DA().prd_get_umbral(Index);
        }
        public Dictionary<string, object> prd_inserta_umbral(T_MAE_UMBRAL_LV o_T_MAE_UMBRAL_LV)
        {
            return new T_MAE_UMBRAL_LV_DA().prd_inserta_umbral(o_T_MAE_UMBRAL_LV);
        }
    }
}
