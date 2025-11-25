using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ITEM_CONFORMIDAD_PA_LN
    {
        public Dictionary<string, object> prd_inserta_item_conf_pa(T_GEND_ITEM_CONFORMIDAD_PA o_TGEND_ITEMCONFORMIDADPA)
        {
            return new T_GEND_ITEM_CONFORMIDAD_PA_DA().prd_inserta_item_conf_pa(o_TGEND_ITEMCONFORMIDADPA);
        }
        public Dictionary<string, object> prd_actualiza_item_conf_pa(T_GEND_ITEM_CONFORMIDAD_PA o_TGEND_ITEMCONFORMIDADPA)
        {
            return new T_GEND_ITEM_CONFORMIDAD_PA_DA().prd_actualiza_item_conf_pa(o_TGEND_ITEMCONFORMIDADPA);
        }
    }
}
