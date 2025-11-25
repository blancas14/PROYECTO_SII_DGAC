using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ESTRUCTURA_EXAMEN_PVE_LN
    {
        public List<T_MAE_ESTRUCTURA_EXAMEN_PVE> prd_Search_Estructura_Examen_Pve(T_MAE_ESTRUCTURA_EXAMEN_PVE p_Mae_Estructura_Examen_Pve, int NumPag, int CantRegxPag)
        {
            return new T_MAE_ESTRUCTURA_EXAMEN_PVE_DA().prd_Search_Estructura_Examen_Pve(p_Mae_Estructura_Examen_Pve, NumPag, CantRegxPag);
        }

        public T_MAE_ESTRUCTURA_EXAMEN_PVE prd_Get_Estructura_Examen_Pve(string XID_ESTRUCTURA_EXAMEN_PVE)
        {
            return new T_MAE_ESTRUCTURA_EXAMEN_PVE_DA().prd_Get_Estructura_Examen_Pve(XID_ESTRUCTURA_EXAMEN_PVE);
        }

        public Dictionary<string, object> prd_Insert_Estructura_Examen_Pve(T_MAE_ESTRUCTURA_EXAMEN_PVE o_Mae_Estructura_Examen_Pve)
        {
            return new T_MAE_ESTRUCTURA_EXAMEN_PVE_DA().prd_Insert_Estructura_Examen_Pve(o_Mae_Estructura_Examen_Pve);
        }

        public Dictionary<string, object> prd_Update_Estructura_Examen_Pve(T_MAE_ESTRUCTURA_EXAMEN_PVE o_Mae_Estructura_Examen_Pve)
        {
            return new T_MAE_ESTRUCTURA_EXAMEN_PVE_DA().prd_Update_Estructura_Examen_Pve(o_Mae_Estructura_Examen_Pve);
        }

        public List<T_MAE_ESTRUCTURA_EXAMEN_PVE> prd_Select_Estructura_Examen_Pve()
        {
            return new T_MAE_ESTRUCTURA_EXAMEN_PVE_DA().prd_Select_Estructura_Examen_Pve();
        }
    }
}
