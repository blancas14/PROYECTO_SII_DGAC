using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_BUSQUEDA_LV_LN
    {
        public T_MAE_BUSQUEDA_LV prd_get_busqueda(string Index)
        {
            return new T_MAE_BUSQUEDA_LV_DA().prd_get_busqueda(Index);
        }
        public Dictionary<string, object> prd_inserta_busqueda(T_MAE_BUSQUEDA_LV o_T_MAE_BUSQUEDA_LV)
        {
            return new T_MAE_BUSQUEDA_LV_DA().prd_inserta_busqueda(o_T_MAE_BUSQUEDA_LV);
        }
    }
}
