using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GENM_RATING_FORM_PVE_LN
    {
        public T_GENM_RATING_FORM_PVE prd_Get_Rating_Form_Pve(string XID_RATING_FORM_PVE)
        {
            return new T_GENM_RATING_FORM_PVE_DA().prd_Get_Rating_Form_Pve(XID_RATING_FORM_PVE);
        }

        public Dictionary<string, object> prd_Insert_Rating_Form_Pve(T_GENM_RATING_FORM_PVE o_Genm_Rating_Form_Pve)
        {
            return new T_GENM_RATING_FORM_PVE_DA().prd_Insert_Rating_Form_Pve(o_Genm_Rating_Form_Pve);
        }

        public Dictionary<string, object> prd_Update_Rating_Form_Pve(T_GENM_RATING_FORM_PVE o_Genm_Rating_Form_Pve)
        {
            return new T_GENM_RATING_FORM_PVE_DA().prd_Update_Rating_Form_Pve(o_Genm_Rating_Form_Pve);
        }
    }
}
