using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PERFIL_V2_LN
    {
        public List<T_GENM_PERFIL> prd_Search_Perfil(T_GENM_PERFIL p_Genm_Perfil, int NumPag, int CantRegxPag)
        {
            return new T_GENM_PERFIL_V2_DA().prd_Search_Perfil(p_Genm_Perfil, NumPag, CantRegxPag);
        }

        public T_GENM_PERFIL prd_Get_Perfil(string XID_PERFIL)
        {
            return new T_GENM_PERFIL_V2_DA().prd_Get_Perfil(XID_PERFIL);
        }

        public Dictionary<string, object> prd_Insert_Perfil(T_GENM_PERFIL o_Genm_Perfil)
        {
            return new T_GENM_PERFIL_V2_DA().prd_Insert_Perfil(o_Genm_Perfil);
        }

        public Dictionary<string, object> prd_Update_Perfil(T_GENM_PERFIL o_Genm_Perfil)
        {
            return new T_GENM_PERFIL_V2_DA().prd_Update_Perfil(o_Genm_Perfil);
        }

        public List<T_GENM_MENU> prd_Select_Menu(string XID_PERFIL)
        {
            return new T_GENM_PERFIL_V2_DA().prd_Select_Menu(XID_PERFIL);
        }

        public List<T_GEND_PERFIL_URL> prd_Select_Perfil_Url(string XID_PERFIL)
        {
            return new T_GENM_PERFIL_V2_DA().prd_Select_Perfil_Url(XID_PERFIL);
        }
    }
}
