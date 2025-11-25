using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ESTRUCTURA_PREGUNTA_PVE_LN
    {
        public List<T_MAE_ESTRUCTURA_PREGUNTA_PVE> prd_Search_Estructura_Pregunta_Pve(T_MAE_ESTRUCTURA_PREGUNTA_PVE p_Mae_Estructura_Pregunta_Pve)
        {
            return new T_MAE_ESTRUCTURA_PREGUNTA_PVE_DA().prd_Search_Estructura_Pregunta_Pve(p_Mae_Estructura_Pregunta_Pve);
        }

        public T_MAE_ESTRUCTURA_PREGUNTA_PVE prd_Get_Estructura_Pregunta_Pve(string XID_ESTRUCTURA_PREGUNTA_PVE)
        {
            return new T_MAE_ESTRUCTURA_PREGUNTA_PVE_DA().prd_Get_Estructura_Pregunta_Pve(XID_ESTRUCTURA_PREGUNTA_PVE);
        }

        public Dictionary<string, object> prd_Insert_Estructura_Pregunta_Pve(T_MAE_ESTRUCTURA_PREGUNTA_PVE o_Mae_Estructura_Pregunta_Pve)
        {
            return new T_MAE_ESTRUCTURA_PREGUNTA_PVE_DA().prd_Insert_Estructura_Pregunta_Pve(o_Mae_Estructura_Pregunta_Pve);
        }

        public Dictionary<string, object> prd_Update_Estructura_Pregunta_Pve(T_MAE_ESTRUCTURA_PREGUNTA_PVE o_Mae_Estructura_Pregunta_Pve)
        {
            return new T_MAE_ESTRUCTURA_PREGUNTA_PVE_DA().prd_Update_Estructura_Pregunta_Pve(o_Mae_Estructura_Pregunta_Pve);
        }

        public List<T_MAE_ESTRUCTURA_PREGUNTA_PVE> prd_Select_Estructura_Pregunta_Pve(string XID_ESTRUCTURA_SECCION_PVE)
        {
            return new T_MAE_ESTRUCTURA_PREGUNTA_PVE_DA().prd_Select_Estructura_Pregunta_Pve(XID_ESTRUCTURA_SECCION_PVE);
        }

        public Dictionary<string, object> prd_Order_Estructura_Pregunta_Pve(List<T_MAE_ESTRUCTURA_PREGUNTA_PVE> l_Mae_Estructura_Pregunta_Pve)
        {
            return new T_MAE_ESTRUCTURA_PREGUNTA_PVE_DA().prd_Order_Estructura_Pregunta_Pve(l_Mae_Estructura_Pregunta_Pve);
        }
    }
}
