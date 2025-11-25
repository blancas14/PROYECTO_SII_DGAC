using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public partial class T_GENM_CONTENIDO_LISTA_PS_LN
    {
        public Dictionary<string, object> prd_inserta_contenido(T_GENM_CONTENIDO_LISTA_PS o_TGENM_CONTENIDO_LISTA_PS)
        {
            return new T_GENM_CONTENIDO_LISTA_PS_DA().prd_inserta_contenido(o_TGENM_CONTENIDO_LISTA_PS);
        }
        public Dictionary<string, object> prd_update_contenido(T_GENM_CONTENIDO_LISTA_PS o_TGENM_CONTENIDO_LISTA_PS)
        {
            return new T_GENM_CONTENIDO_LISTA_PS_DA().prd_update_contenido(o_TGENM_CONTENIDO_LISTA_PS);
        }
        public List<T_GENM_CONTENIDO_LISTA_PS> prd_sel_contenido_lista_ps(string Index)
        {
            return new T_GENM_CONTENIDO_LISTA_PS_DA().prd_sel_contenido_lista_ps(Index);
        }
        public bool prd_actualizar_movimiento_menu(string IN_ID_MENU_ORIGEN, string IN_ID_MENU_DESTINO, string IN_MODO, int IN_ID_USUARIO, DateTime IN_FECHA)
        {
            return new T_GENM_CONTENIDO_LISTA_PS_DA().prd_actualizar_movimiento_menu(IN_ID_MENU_ORIGEN, IN_ID_MENU_DESTINO, IN_MODO, IN_ID_USUARIO, IN_FECHA);
        }
        public T_GENM_CONTENIDO_LISTA_PS prd_get_contenido_lista_ps(T_GENM_CONTENIDO_LISTA_PS o_TGENM_CONTENIDO_LISTA_PS)
        {
            return new T_GENM_CONTENIDO_LISTA_PS_DA().prd_get_contenido_lista_ps(o_TGENM_CONTENIDO_LISTA_PS);
        }
    }
}
