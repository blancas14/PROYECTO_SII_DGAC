using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_MENU_V2_LN
    {
        public List<T_GENM_MENU> prd_Search_Menu(T_GENM_MENU p_Genm_Menu)
        {
            return new T_GENM_MENU_V2_DA().prd_Search_Menu(p_Genm_Menu);
        }

        public T_GENM_MENU prd_Get_Menu(string XID_MENU)
        {
            return new T_GENM_MENU_V2_DA().prd_Get_Menu(XID_MENU);
        }

        public Dictionary<string, object> prd_Insert_Menu(T_GENM_MENU o_Genm_Menu)
        {
            return new T_GENM_MENU_V2_DA().prd_Insert_Menu(o_Genm_Menu);
        }

        public Dictionary<string, object> prd_Update_Menu(T_GENM_MENU o_Genm_Menu)
        {
            return new T_GENM_MENU_V2_DA().prd_Update_Menu(o_Genm_Menu);
        }

        public Dictionary<string, object> prd_Move_Menu(T_GENM_MENU o_Genm_Menu)
        {
            return new T_GENM_MENU_V2_DA().prd_Move_Menu(o_Genm_Menu);
        }
    }
}
