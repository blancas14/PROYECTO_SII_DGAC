using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_MAE_SCORE_COMLING_PVE_LN
    {
        public List<T_MAE_SCORE_COMLING_PVE> prd_Search_Score_Comling_Pve(T_MAE_SCORE_COMLING_PVE p_Mae_Score_Comling_Pve, int NumPag, int CantRegxPag)
        {
            return new T_MAE_SCORE_COMLING_PVE_DA().prd_Search_Score_Comling_Pve(p_Mae_Score_Comling_Pve, NumPag, CantRegxPag);
        }

        public T_MAE_SCORE_COMLING_PVE prd_Get_Score_Comling_Pve(string XID_SCORE_COMLING_PVE)
        {
            return new T_MAE_SCORE_COMLING_PVE_DA().prd_Get_Score_Comling_Pve(XID_SCORE_COMLING_PVE);
        }

        public Dictionary<string, object> prd_Insert_Score_Comling_Pve(T_MAE_SCORE_COMLING_PVE o_Mae_Score_Comling_Pve)
        {
            return new T_MAE_SCORE_COMLING_PVE_DA().prd_Insert_Score_Comling_Pve(o_Mae_Score_Comling_Pve);
        }

        public Dictionary<string, object> prd_Update_Score_Comling_Pve(T_MAE_SCORE_COMLING_PVE o_Mae_Score_Comling_Pve)
        {
            return new T_MAE_SCORE_COMLING_PVE_DA().prd_Update_Score_Comling_Pve(o_Mae_Score_Comling_Pve);
        }

        public List<T_MAE_SCORE_COMLING_PVE> prd_Select_Score_Comling_Pve()
        {
            return new T_MAE_SCORE_COMLING_PVE_DA().prd_Select_Score_Comling_Pve();
        }
    }
}
