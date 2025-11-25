using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TEMA_PVE_LN
    {
        public List<T_MAE_TEMA_PVE> prd_Search_Tema_Pve(T_MAE_TEMA_PVE p_Mae_Tema_Pve, int NumPag, int CantRegxPag)
        {
            return new T_MAE_TEMA_PVE_DA().prd_Search_Tema_Pve(p_Mae_Tema_Pve, NumPag, CantRegxPag);
        }

        public T_MAE_TEMA_PVE prd_Get_Tema_Pve(string XID_TEMA_PVE)
        {
            return new T_MAE_TEMA_PVE_DA().prd_Get_Tema_Pve(XID_TEMA_PVE);
        }

        public Dictionary<string, object> prd_Insert_Tema_Pve(T_MAE_TEMA_PVE o_Mae_Tema_Pve)
        {
            return new T_MAE_TEMA_PVE_DA().prd_Insert_Tema_Pve(o_Mae_Tema_Pve);
        }

        public Dictionary<string, object> prd_Update_Tema_Pve(T_MAE_TEMA_PVE o_Mae_Tema_Pve)
        {
            return new T_MAE_TEMA_PVE_DA().prd_Update_Tema_Pve(o_Mae_Tema_Pve);
        }

        public List<T_MAE_TEMA_PVE> prd_Select_Tema_Pve()
        {
            return new T_MAE_TEMA_PVE_DA().prd_Select_Tema_Pve();
        }
    }
}
