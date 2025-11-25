using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_MAE_EVIDENCIA_OACI_LN
    {
        public List<T_MAE_EVIDENCIA_OACI> prd_Search_Evidencia_Oaci(T_MAE_EVIDENCIA_OACI p_Mae_Evidencia_Oaci, int NumPag, int CantRegxPag)
        {
            return new T_MAE_EVIDENCIA_OACI_DA().prd_Search_Evidencia_Oaci(p_Mae_Evidencia_Oaci, NumPag, CantRegxPag);
        }

        public T_MAE_EVIDENCIA_OACI prd_Get_Evidencia_Oaci(string XID_EVIDENCIA_OACI)
        {
            return new T_MAE_EVIDENCIA_OACI_DA().prd_Get_Evidencia_Oaci(XID_EVIDENCIA_OACI);
        }

        public Dictionary<string, object> prd_Insert_Evidencia_Oaci(T_MAE_EVIDENCIA_OACI o_Mae_Evidencia_Oaci)
        {
            return new T_MAE_EVIDENCIA_OACI_DA().prd_Insert_Evidencia_Oaci(o_Mae_Evidencia_Oaci);
        }

        public Dictionary<string, object> prd_Update_Evidencia_Oaci(T_MAE_EVIDENCIA_OACI o_Mae_Evidencia_Oaci)
        {
            return new T_MAE_EVIDENCIA_OACI_DA().prd_Update_Evidencia_Oaci(o_Mae_Evidencia_Oaci);
        }

        public List<T_MAE_EVIDENCIA_OACI> prd_Select_Evidencia_Oaci()
        {
            return new T_MAE_EVIDENCIA_OACI_DA().prd_Select_Evidencia_Oaci();
        }
    }
}
