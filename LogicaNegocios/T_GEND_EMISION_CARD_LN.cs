using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_EMISION_CARD_LN
    {
        public Dictionary<string, object> prd_inserta_emision_card(T_GEND_EMISION_CARD o_T_GEND_EMISION_CARD)
        {
            return new T_GEND_EMISION_CARD_DA().prd_inserta_emision_card(o_T_GEND_EMISION_CARD);
        }
        public string prd_contador_emision_card(string XID_LICENCIA)
        {
            return new T_GEND_EMISION_CARD_DA().prd_contador_emision_card(XID_LICENCIA);
        }

    }
}
