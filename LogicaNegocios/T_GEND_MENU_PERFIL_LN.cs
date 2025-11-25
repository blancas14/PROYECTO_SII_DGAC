using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_MENU_PERFIL_LN
    {
        public bool prd_menu_perfil_actualiza(T_GEND_MENU_PERFIL o_T_Gend_Menu_Perfil)
        {
            return new T_GEND_MENU_PERFIL_DA().prd_menu_perfil_actualiza(o_T_Gend_Menu_Perfil);
        }
    }
}
