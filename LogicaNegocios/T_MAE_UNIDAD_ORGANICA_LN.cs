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
    public class T_MAE_UNIDAD_ORGANICA_LN
    {
        public List<T_MAE_UNIDAD_ORGANICA> prd_lista_UnidadOrganica()
        {
            return new T_MAE_UNIDAD_ORGANICA_DA().prd_lista_Unidad();
        }
        public List<T_MAE_UNIDAD_ORGANICA> prd_sel_pag_dependencia(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_UNIDAD_ORGANICA_DA().prd_sel_pag_dependencia(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_UNIDAD_ORGANICA prd_det_dependencia(T_MAE_UNIDAD_ORGANICA o_MAE_UNIDAD_ORGANICA)
        {
            return new T_MAE_UNIDAD_ORGANICA_DA().prd_det_dependencia(o_MAE_UNIDAD_ORGANICA);
        }
        public Dictionary<string, object> prd_inserta_dependencia(T_MAE_UNIDAD_ORGANICA o_TMAE_UNIDAD_ORGANICA)
        {
            return new T_MAE_UNIDAD_ORGANICA_DA().prd_inserta_dependencia(o_TMAE_UNIDAD_ORGANICA);
        }
        public Dictionary<string, object> prd_actualiza_dependencia(T_MAE_UNIDAD_ORGANICA o_TMAE_UNIDAD_ORGANICA)
        {
            return new T_MAE_UNIDAD_ORGANICA_DA().prd_actualiza_dependencia(o_TMAE_UNIDAD_ORGANICA);
        }
        public bool prd_ActualizarMovimiento_menu(string IN_ID_MENU_ORIGEN, string IN_ID_MENU_DESTINO,
            string IN_MODO, int IN_ID_USUARIO, DateTime IN_FECHA)
        {
            return new T_MAE_UNIDAD_ORGANICA_DA().prd_ActualizarMovimiento_menu(IN_ID_MENU_ORIGEN, IN_ID_MENU_DESTINO
                    , IN_MODO, IN_ID_USUARIO, IN_FECHA);
        }

        public Dictionary<string, object> prd_inserta_Accion(T_MAE_UNIDAD_ACCION o_TMAE_UNIDAD_ACCION)
        {
            return new T_MAE_UNIDAD_ACCION_DA().prd_inserta_Accion(o_TMAE_UNIDAD_ACCION);
        }
        public Dictionary<string, object> prd_actualiza_Accion(T_MAE_UNIDAD_ACCION o_TMAE_UNIDAD_ACCION)
        {
            return new T_MAE_UNIDAD_ACCION_DA().prd_actualiza_Accion(o_TMAE_UNIDAD_ACCION);
        }
    }
}
