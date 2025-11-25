using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_MENU_LN
    {
        public List<T_GENM_MENU> prd_lista_menu()
        {
            return new T_GENM_MENU_DA().prd_lista_menu();
        }
        public List<T_GENM_MENU> prd_lista_menu2(string Perfil)
        {
            return new T_GENM_MENU_DA().prd_lista_menu2(Perfil);
        }
        public bool prd_ActualizarMovimiento_menu(string IN_ID_MENU_ORIGEN, string IN_ID_MENU_DESTINO,
            string IN_MODO, int IN_ID_USUARIO, DateTime IN_FECHA)
        {
            return new T_GENM_MENU_DA().prd_ActualizarMovimiento_menu(IN_ID_MENU_ORIGEN, IN_ID_MENU_DESTINO
                    , IN_MODO, IN_ID_USUARIO, IN_FECHA);
        }
        public T_GENM_MENU prd_detalle_menu(string XMENU)
        {
            return new T_GENM_MENU_DA().prd_detalle_menu(XMENU);
        }
        public bool prd_inserta_menu(T_GENM_MENU o_Genm_Menu)
        {
            return new T_GENM_MENU_DA().prd_inserta_menu(o_Genm_Menu);
        }
        public bool prd_actualiza_menu(T_GENM_MENU o_Genm_Menu)
        {
            return new T_GENM_MENU_DA().prd_actualiza_menu(o_Genm_Menu);
        }

        public List<T_GENM_MENU> prd_lista_menuE(string Perfil)
        {
            return new T_GENM_MENU_DA().prd_lista_menuE(Perfil);
        }
    }
}
