using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_MAE_TEMA_RPAS_PVE_LN
    {
        public List<T_MAE_TEMA_RPAS_PVE> prd_Search_Tema_RPAS_Pve(T_MAE_TEMA_RPAS_PVE p_Mae_Tema_RPAS_Pve, int NumPag, int CantRegxPag)
        {
            return new T_MAE_TEMA_RPAS_PVE_DA().prd_Search_Tema_RPAS_Pve(p_Mae_Tema_RPAS_Pve, NumPag, CantRegxPag);
        }

        public T_MAE_TEMA_RPAS_PVE prd_Get_Tema_RPAS_Pve(string XID_TEMA_RPAS_PVE)
        {
            return new T_MAE_TEMA_RPAS_PVE_DA().prd_Get_Tema_RPAS_Pve(XID_TEMA_RPAS_PVE);
        }

        public Dictionary<string, object> prd_Insert_Tema_RPAS_Pve(T_MAE_TEMA_RPAS_PVE o_Mae_Tema_RPAS_Pve)
        {
            return new T_MAE_TEMA_RPAS_PVE_DA().prd_Insert_Tema_RPAS_Pve(o_Mae_Tema_RPAS_Pve);
        }

        public Dictionary<string, object> prd_Update_Tema_RPAS_Pve(T_MAE_TEMA_RPAS_PVE o_Mae_Tema_RPAS_Pve)
        {
            return new T_MAE_TEMA_RPAS_PVE_DA().prd_Update_Tema_RPAS_Pve(o_Mae_Tema_RPAS_Pve);
        }

        public List<T_MAE_TEMA_RPAS_PVE> prd_Select_Tema_RPAS_Pve()
        {
            return new T_MAE_TEMA_RPAS_PVE_DA().prd_Select_Tema_RPAS_Pve();
        }
    }
}
