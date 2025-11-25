using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GEND_INSPECTOR_CARD_LN
    {
        public List<T_GEND_INSPECTOR_CARD> prd_Search_Inspector_Card(T_GEND_INSPECTOR_CARD p_Gend_Inspector_Card, int NumPag, int CantRegxPag)
        {
            return new T_GEND_INSPECTOR_CARD_DA().prd_Search_Inspector_Card(p_Gend_Inspector_Card, NumPag, CantRegxPag);
        }

        public T_GEND_INSPECTOR_CARD prd_Get_Inspector_Card(string XID_INSPECTOR_CARD)
        {
            return new T_GEND_INSPECTOR_CARD_DA().prd_Get_Inspector_Card(XID_INSPECTOR_CARD);
        }

        public Dictionary<string, object> prd_Cancel_Inspector_Card(T_GEND_INSPECTOR_CARD o_Gend_Inspector_Card)
        {
            return new T_GEND_INSPECTOR_CARD_DA().prd_Cancel_Inspector_Card(o_Gend_Inspector_Card);
        }

        public Dictionary<string, object> prd_Devolucion_Inspector_Card(T_GEND_INSPECTOR_CARD o_Gend_Inspector_Card)
        {
            return new T_GEND_INSPECTOR_CARD_DA().prd_Devolucion_Inspector_Card(o_Gend_Inspector_Card);
        }

        public List<T_GEND_INSPECTOR_CARD> prd_Export_Inspector_Card(T_GEND_INSPECTOR_CARD p_Gend_Inspector_Card)
        {
            return new T_GEND_INSPECTOR_CARD_DA().prd_Export_Inspector_Card(p_Gend_Inspector_Card);
        }

        public Dictionary<string, object> prd_Recover_Inspector_Card(T_GEND_INSPECTOR_CARD o_Gend_Inspector_Card)
        {
            return new T_GEND_INSPECTOR_CARD_DA().prd_Recover_Inspector_Card(o_Gend_Inspector_Card);
        }
    }
}
