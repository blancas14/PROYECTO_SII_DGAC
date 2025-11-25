using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_MAE_ESTRUCTURA_PARTE_PVE_LN
    {
        public List<T_MAE_ESTRUCTURA_PARTE_PVE> prd_Search_Estructura_Parte_Pve(T_MAE_ESTRUCTURA_PARTE_PVE p_Mae_Estructura_Parte_Pve)
        {
            return new T_MAE_ESTRUCTURA_PARTE_PVE_DA().prd_Search_Estructura_Parte_Pve(p_Mae_Estructura_Parte_Pve);
        }

        public T_MAE_ESTRUCTURA_PARTE_PVE prd_Get_Estructura_Parte_Pve(string XID_ESTRUCTURA_PARTE_PVE)
        {
            return new T_MAE_ESTRUCTURA_PARTE_PVE_DA().prd_Get_Estructura_Parte_Pve(XID_ESTRUCTURA_PARTE_PVE);
        }

        public Dictionary<string, object> prd_Insert_Estructura_Parte_Pve(T_MAE_ESTRUCTURA_PARTE_PVE o_Mae_Estructura_Parte_Pve)
        {
            return new T_MAE_ESTRUCTURA_PARTE_PVE_DA().prd_Insert_Estructura_Parte_Pve(o_Mae_Estructura_Parte_Pve);
        }

        public Dictionary<string, object> prd_Update_Estructura_Parte_Pve(T_MAE_ESTRUCTURA_PARTE_PVE o_Mae_Estructura_Parte_Pve)
        {
            return new T_MAE_ESTRUCTURA_PARTE_PVE_DA().prd_Update_Estructura_Parte_Pve(o_Mae_Estructura_Parte_Pve);
        }

        public List<T_MAE_ESTRUCTURA_PARTE_PVE> prd_Select_Estructura_Parte_Pve(string XID_ESTRUCTURA_EXAMEN_PVE)
        {
            return new T_MAE_ESTRUCTURA_PARTE_PVE_DA().prd_Select_Estructura_Parte_Pve(XID_ESTRUCTURA_EXAMEN_PVE);
        }

        public Dictionary<string, object> prd_Order_Estructura_Parte_Pve(List<T_MAE_ESTRUCTURA_PARTE_PVE> l_Mae_Estructura_Parte_Pve)
        {
            return new T_MAE_ESTRUCTURA_PARTE_PVE_DA().prd_Order_Estructura_Parte_Pve(l_Mae_Estructura_Parte_Pve);
        }
    }
}
