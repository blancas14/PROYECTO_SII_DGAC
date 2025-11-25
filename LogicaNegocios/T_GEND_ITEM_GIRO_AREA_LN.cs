using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ITEM_GIRO_AREA_LN
    {
        public List<T_GEND_ITEM_GIRO_AREA> prd_lista_ItemGiroArea(string xid_GiroAreaEval)
        {
            return new T_GEND_ITEM_GIRO_AREA_DA().prd_lista_ItemGiroArea(xid_GiroAreaEval);
        }
        public bool prd_ActualizarMovimiento_menu(string IN_ID_MENU_ORIGEN, string IN_ID_MENU_DESTINO,
            string IN_MODO, int IN_ID_USUARIO, DateTime IN_FECHA)
        {
            return new T_GEND_ITEM_GIRO_AREA_DA().prd_ActualizarMovimiento_menu(IN_ID_MENU_ORIGEN, IN_ID_MENU_DESTINO
                    , IN_MODO, IN_ID_USUARIO, IN_FECHA);
        }

        public T_GEND_ITEM_GIRO_AREA prd_det_Item(T_GEND_ITEM_GIRO_AREA o_MAE_UNIDAD_ORGANICA)
        {
            return new T_GEND_ITEM_GIRO_AREA_DA().prd_det_Item(o_MAE_UNIDAD_ORGANICA);
        }

        public Dictionary<string, object> prd_inserta_Item(T_GEND_ITEM_GIRO_AREA objItem)
        {
            return new T_GEND_ITEM_GIRO_AREA_DA().prd_inserta_Item(objItem);
        }
        public Dictionary<string, object> prd_actualiza_Item(T_GEND_ITEM_GIRO_AREA objItem)
        {
            return new T_GEND_ITEM_GIRO_AREA_DA().prd_actualiza_item(objItem);
        }
        public List<T_GEND_ITEM_GIRO_AREA> prd_DSelectListaVerificacion(string xid_GiroAreaEval)
        {
            return new T_GEND_ITEM_GIRO_AREA_DA().prd_DSelectListaVerificacion(xid_GiroAreaEval);
        }

        public T_GEND_ITEM_GIRO_AREA prd_msSelectItemevaluacion(string xid_item)
        {
            return new T_GEND_ITEM_GIRO_AREA_DA().prd_msSelectItemevaluacion(xid_item);
        }


    }
}
