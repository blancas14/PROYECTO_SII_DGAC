using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GEND_DIM_INTER_RATING_LN
    {
        public List<T_GEND_DIM_INTER_RATING> prd_Search_Dim_Inter_Rating(T_GEND_DIM_INTER_RATING p_Gend_Dim_Inter_Rating)
        {
            return new T_GEND_DIM_INTER_RATING_DA().prd_Search_Dim_Inter_Rating(p_Gend_Dim_Inter_Rating);
        }

        public T_GEND_DIM_INTER_RATING prd_Get_Dim_Inter_Rating(string XID_DIM_INTER_RATING)
        {
            return new T_GEND_DIM_INTER_RATING_DA().prd_Get_Dim_Inter_Rating(XID_DIM_INTER_RATING);
        }

        public Dictionary<string, object> prd_Update_Dim_Inter_Rating(T_GEND_DIM_INTER_RATING o_Gend_Dim_Inter_Rating)
        {
            return new T_GEND_DIM_INTER_RATING_DA().prd_Update_Dim_Inter_Rating(o_Gend_Dim_Inter_Rating);
        }
    }
}
