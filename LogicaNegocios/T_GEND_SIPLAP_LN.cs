using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GEND_SIPLAP_LN
    {
        public List<T_GEND_SIPLAP> prd_Search_SIPLAP(T_GEND_SIPLAP p_Gend_Siplap, int NumPag, int CantRegxPag)
        {
            return new T_GEND_SIPLAP_DA().prd_Search_SIPLAP(p_Gend_Siplap, NumPag, CantRegxPag);
        }

        public T_GEND_SIPLAP prd_Get_SIPLAP(string XID_SIPLAP)
        {
            return new T_GEND_SIPLAP_DA().prd_Get_SIPLAP(XID_SIPLAP);
        }

        public List<T_GENM_PERSONAL_AERONAUTICO> prd_Get_Personal_Aeronautico_LAP()
        {
            return new T_GEND_SIPLAP_DA().prd_Get_Personal_Aeronautico_LAP();
        }

        public Dictionary<string, object> prd_Insert_SIPLAP(T_GEND_SIPLAP o_Gend_Siplap)
        {
            return new T_GEND_SIPLAP_DA().prd_Insert_SIPLAP(o_Gend_Siplap);
        }

        public Dictionary<string, object> prd_Update_SIPLAP(T_GEND_SIPLAP o_Gend_Siplap)
        {
            return new T_GEND_SIPLAP_DA().prd_Update_SIPLAP(o_Gend_Siplap);
        }

        public List<T_GENM_RECORD_HORA> prd_Select_Hora_SIPLAP(string XID_ANO, string XID_MES)
        {
            return new T_GEND_SIPLAP_DA().prd_Select_Hora_SIPLAP(XID_ANO, XID_MES);
        }
    }
}
