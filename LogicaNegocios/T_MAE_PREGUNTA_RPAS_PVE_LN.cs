using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_MAE_PREGUNTA_RPAS_PVE_LN
    {
        public List<T_MAE_PREGUNTA_RPAS_PVE> prd_Search_Pregunta_RPAS_Pve(T_MAE_PREGUNTA_RPAS_PVE p_Genm_Pregunta_RPAS_Pve, int NumPag, int CantRegxPag)
        {
            return new T_MAE_PREGUNTA_RPAS_PVE_DA().prd_Search_Pregunta_RPAS_Pve(p_Genm_Pregunta_RPAS_Pve, NumPag, CantRegxPag);
        }
        
        public T_MAE_PREGUNTA_RPAS_PVE prd_Get_Pregunta_RPAS_Pve(string XID_PREGUNTA_RPAS_PVE)
        {
            return new T_MAE_PREGUNTA_RPAS_PVE_DA().prd_Get_Pregunta_RPAS_Pve(XID_PREGUNTA_RPAS_PVE);
        }

        public Dictionary<string, object> prd_Insert_Pregunta_RPAS_Pve(T_MAE_PREGUNTA_RPAS_PVE o_Genm_Pregunta_RPAS_Pve)
        {
            return new T_MAE_PREGUNTA_RPAS_PVE_DA().prd_Insert_Pregunta_RPAS_Pve(o_Genm_Pregunta_RPAS_Pve);
        }

        public Dictionary<string, object> prd_Update_Pregunta_RPAS_Pve(T_MAE_PREGUNTA_RPAS_PVE o_Genm_Pregunta_RPAS_Pve)
        {
            return new T_MAE_PREGUNTA_RPAS_PVE_DA().prd_Update_Pregunta_RPAS_Pve(o_Genm_Pregunta_RPAS_Pve);
        }
    }
}
