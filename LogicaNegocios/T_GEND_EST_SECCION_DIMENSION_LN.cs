using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_EST_SECCION_DIMENSION_LN
    {
        public List<T_GEND_EST_SECCION_DIMENSION> prd_Search_Est_Seccion_Dimension(T_GEND_EST_SECCION_DIMENSION p_Gend_Est_Seccion_Dimension)
        {
            return new T_GEND_EST_SECCION_DIMENSION_DA().prd_Search_Est_Seccion_Dimension(p_Gend_Est_Seccion_Dimension);
        }

        public T_GEND_EST_SECCION_DIMENSION prd_Get_Est_Seccion_DimensioN(string XID_EST_SECCION_DIMENSION)
        {
            return new T_GEND_EST_SECCION_DIMENSION_DA().prd_Get_Est_Seccion_Dimension(XID_EST_SECCION_DIMENSION);
        }

        public Dictionary<string, object> prd_Insert_Est_Seccion_Dimension(T_GEND_EST_SECCION_DIMENSION o_Gend_Est_Seccion_Dimension)
        {
            return new T_GEND_EST_SECCION_DIMENSION_DA().prd_Insert_Est_Seccion_Dimension(o_Gend_Est_Seccion_Dimension);
        }

        public Dictionary<string, object> prd_Update_Est_Seccion_Dimension(T_GEND_EST_SECCION_DIMENSION o_Gend_Est_Seccion_Dimension)
        {
            return new T_GEND_EST_SECCION_DIMENSION_DA().prd_Update_Est_Seccion_Dimension(o_Gend_Est_Seccion_Dimension);
        }

        public List<T_GEND_EST_SECCION_DIMENSION> prd_Select_Est_Seccion_Dimension(string XID_ESTRUCTURA_EXAMEN_PVE)
        {
            return new T_GEND_EST_SECCION_DIMENSION_DA().prd_Select_Est_Seccion_Dimension(XID_ESTRUCTURA_EXAMEN_PVE);
        }
    }
}
