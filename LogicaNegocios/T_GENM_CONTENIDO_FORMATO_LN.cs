using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CONTENIDO_FORMATO_LN
    {
        public Dictionary<string, object> prd_inserta_contenido(T_GENM_CONTENIDO_FORMATO o_TGENM_CONTENIDO_FORMATO)
        {
            return new T_GENM_CONTENIDO_FORMATO_DA().prd_inserta_contenido(o_TGENM_CONTENIDO_FORMATO);
        }
        public Dictionary<string, object> prd_actualiza_contenido(T_GENM_CONTENIDO_FORMATO o_TGENM_CONTENIDO_FORMATO)
        {
            return new T_GENM_CONTENIDO_FORMATO_DA().prd_actualiza_contenido(o_TGENM_CONTENIDO_FORMATO);
        }
        public T_GENM_CONTENIDO_FORMATO prd_get_contenido_formato(T_GENM_CONTENIDO_FORMATO o_TGENM_CONTENIDO_FORMATO)
        {
            return new T_GENM_CONTENIDO_FORMATO_DA().prd_get_contenido_formato(o_TGENM_CONTENIDO_FORMATO);
        }
        public List<T_GENM_CONTENIDO_FORMATO> prd_sel_contenido_formato(string Index)
        {
            return new T_GENM_CONTENIDO_FORMATO_DA().prd_sel_contenido_formato(Index);
        }
        public bool prd_actualizar_movimiento_menu(string IN_ID_MENU_ORIGEN, string IN_ID_MENU_DESTINO, string IN_MODO, int IN_ID_USUARIO, DateTime IN_FECHA)
        {
            return new T_GENM_CONTENIDO_FORMATO_DA().prd_actualizar_movimiento_menu(IN_ID_MENU_ORIGEN, IN_ID_MENU_DESTINO, IN_MODO, IN_ID_USUARIO, IN_FECHA);
        }
    }
}
