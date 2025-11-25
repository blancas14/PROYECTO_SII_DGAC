using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GEND_ITEM_LISTA_EVA_RPAS_LN
    {
        public List<T_GEND_ITEM_LISTA_EVA_RPAS> PRD_SELECT_ITEM_BY_FORMATO(string XID_FORMATO_LISTA)
        {
            return new T_GEND_ITEM_LISTA_EVA_RPAS_DA().PRD_SELECT_ITEM_BY_FORMATO(XID_FORMATO_LISTA);
        }

        public Dictionary<string, object> PRD_INSERT_LISTA_VERIFICACION_RPAS(T_GEND_ITEM_LISTA_EVA_RPAS obj, XElement xEleItem)
        {
            return new T_GEND_ITEM_LISTA_EVA_RPAS_DA().PRD_INSERT_LISTA_VERIFICACION_RPAS(obj, xEleItem);
        }
    }
}
