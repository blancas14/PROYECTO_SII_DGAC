using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_CRITERIO_EVALUACION_PVE_LN
    {
        public List<T_MAE_CRITERIO_EVALUACION_PVE> prd_Search_Criterio_Evaluacion_Pve(T_MAE_CRITERIO_EVALUACION_PVE p_Mae_Criterio_Evaluacion_Pve)
        {
            return new T_MAE_CRITERIO_EVALUACION_PVE_DA().prd_Search_Criterio_Evaluacion_Pve(p_Mae_Criterio_Evaluacion_Pve);
        }

        public T_MAE_CRITERIO_EVALUACION_PVE prd_Get_Criterio_Evaluacion_Pve(string XID_CRITERIO_EVALUACION_PVE)
        {
            return new T_MAE_CRITERIO_EVALUACION_PVE_DA().prd_Get_Criterio_Evaluacion_Pve(XID_CRITERIO_EVALUACION_PVE);
        }

        public Dictionary<string, object> prd_Insert_Criterio_Evaluacion_Pve(T_MAE_CRITERIO_EVALUACION_PVE o_Mae_Criterio_Evaluacion_Pve)
        {
            return new T_MAE_CRITERIO_EVALUACION_PVE_DA().prd_Insert_Criterio_Evaluacion_Pve(o_Mae_Criterio_Evaluacion_Pve);
        }

        public Dictionary<string, object> prd_Update_Criterio_Evaluacion_Pve(T_MAE_CRITERIO_EVALUACION_PVE o_Mae_Criterio_Evaluacion_Pve)
        {
            return new T_MAE_CRITERIO_EVALUACION_PVE_DA().prd_Update_Criterio_Evaluacion_Pve(o_Mae_Criterio_Evaluacion_Pve);
        }

        public List<T_MAE_CRITERIO_EVALUACION_PVE> prd_Select_Criterio_Evaluacion_Pve(string XID_DIM_EVALUACION_PVE)
        {
            return new T_MAE_CRITERIO_EVALUACION_PVE_DA().prd_Select_Criterio_Evaluacion_Pve(XID_DIM_EVALUACION_PVE);
        }

        //public List<T_MAE_CRITERIO_EVALUACION_PVE> prd_GetAll_Criterio_Evaluacion_Pve(string XID_DIM_EVALUACION_PVE)
        //{
        //    return new T_MAE_CRITERIO_EVALUACION_PVE_DA().prd_GetAll_Criterio_Evaluacion_Pve(XID_DIM_EVALUACION_PVE);
        //}

        public Dictionary<string, object> prd_Order_Criterio_Evaluacion_Pve(List<T_MAE_CRITERIO_EVALUACION_PVE> l_Mae_Criterio_Evaluacion_Pve)
        {
            return new T_MAE_CRITERIO_EVALUACION_PVE_DA().prd_Order_Criterio_Evaluacion_Pve(l_Mae_Criterio_Evaluacion_Pve);
        }
    }
}
