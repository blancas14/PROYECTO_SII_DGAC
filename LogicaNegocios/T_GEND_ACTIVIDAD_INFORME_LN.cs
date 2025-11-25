using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GEND_ACTIVIDAD_INFORME_LN
    {
        //public List<T_GEND_ACTIVIDAD_INFORME> prd_Search_Actividad_Informe(T_GEND_ACTIVIDAD_INFORME p_Mae_Actividad_Informe, int NumPag, int CantRegxPag)
        //{
        //    return new T_GEND_ACTIVIDAD_INFORME_DA().prd_Search_Actividad_Informe(p_Mae_Actividad_Informe, NumPag, CantRegxPag);
        //}

        public T_GEND_ACTIVIDAD_INFORME prd_Get_Actividad_Informe(string XID_ACTIVIDAD_INFORME)
        {
            return new T_GEND_ACTIVIDAD_INFORME_DA().prd_Get_Actividad_Informe(XID_ACTIVIDAD_INFORME);
        }

        public Dictionary<string, object> prd_Insert_Actividad_Informe(T_GEND_ACTIVIDAD_INFORME o_Mae_Actividad_Informe)
        {
            return new T_GEND_ACTIVIDAD_INFORME_DA().prd_Insert_Actividad_Informe(o_Mae_Actividad_Informe);
        }

        public Dictionary<string, object> prd_Update_Actividad_Informe(T_GEND_ACTIVIDAD_INFORME o_Mae_Actividad_Informe)
        {
            return new T_GEND_ACTIVIDAD_INFORME_DA().prd_Update_Actividad_Informe(o_Mae_Actividad_Informe);
        }

        public Dictionary<string, object> prd_Delete_Actividad_Informe(T_GEND_ACTIVIDAD_INFORME o_Gend_Actividad_Informe)
        {
            return new T_GEND_ACTIVIDAD_INFORME_DA().prd_Delete_Actividad_Informe(o_Gend_Actividad_Informe);
        }

        public List<T_GEND_ACTIVIDAD_INFORME> prd_Select_Actividad_Informe(string XID_INFORME_OACI)
        {
            return new T_GEND_ACTIVIDAD_INFORME_DA().prd_Select_Actividad_Informe(XID_INFORME_OACI);
        }
    }
}
