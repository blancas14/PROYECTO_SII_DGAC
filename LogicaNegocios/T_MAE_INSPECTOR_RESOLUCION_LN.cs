using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_INSPECTOR_RESOLUCION_LN
    {
        public List<T_MAE_INSPECTOR_RESOLUCION> prd_Search_Inspector_Resolucion(T_MAE_INSPECTOR_RESOLUCION p_Mae_Inspector_Resolucion, int NumPag, int CantRegxPag)
        {
            return new T_MAE_INSPECTOR_RESOLUCION_DA().prd_Search_Inspector_Resolucion(p_Mae_Inspector_Resolucion, NumPag, CantRegxPag);
        }

        public T_MAE_INSPECTOR_RESOLUCION prd_Get_Inspector_Resolucion(string XID_ROL_PREGUNTA_PVE)
        {
            return new T_MAE_INSPECTOR_RESOLUCION_DA().prd_Get_Inspector_Resolucion(XID_ROL_PREGUNTA_PVE);
        }

        public Dictionary<string, object> prd_Insert_Inspector_Resolucion(T_MAE_INSPECTOR_RESOLUCION o_Mae_Inspector_Resolucion)
        {
            return new T_MAE_INSPECTOR_RESOLUCION_DA().prd_Insert_Inspector_Resolucion(o_Mae_Inspector_Resolucion);
        }

        public Dictionary<string, object> prd_Update_Inspector_Resolucion(T_MAE_INSPECTOR_RESOLUCION o_Mae_Inspector_Resolucion)
        {
            return new T_MAE_INSPECTOR_RESOLUCION_DA().prd_Update_Inspector_Resolucion(o_Mae_Inspector_Resolucion);
        }

        public List<T_MAE_INSPECTOR_RESOLUCION> prd_Select_Inspector_Resolucion()
        {
            return new T_MAE_INSPECTOR_RESOLUCION_DA().prd_Select_Inspector_Resolucion();
        }
    }
}
