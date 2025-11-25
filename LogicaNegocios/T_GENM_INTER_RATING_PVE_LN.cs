using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GENM_INTER_RATING_PVE_LN
    {
        public T_GENM_INTER_RATING_PVE prd_Get_Inter_Rating_Pve(string XID_INTER_RATING_PVE)
        {
            return new T_GENM_INTER_RATING_PVE_DA().prd_Get_Inter_Rating_Pve(XID_INTER_RATING_PVE);
        }

        public Dictionary<string, object> prd_Insert_Inter_Rating_Pve(T_GENM_INTER_RATING_PVE o_Genm_Inter_Rating_Pve)
        {
            return new T_GENM_INTER_RATING_PVE_DA().prd_Insert_Inter_Rating_Pve(o_Genm_Inter_Rating_Pve);
        }

        public Dictionary<string, object> prd_Update_Inter_Rating_Pve(T_GENM_INTER_RATING_PVE o_Genm_Inter_Rating_Pve)
        {
            return new T_GENM_INTER_RATING_PVE_DA().prd_Update_Inter_Rating_Pve(o_Genm_Inter_Rating_Pve);
        }
    }
}
