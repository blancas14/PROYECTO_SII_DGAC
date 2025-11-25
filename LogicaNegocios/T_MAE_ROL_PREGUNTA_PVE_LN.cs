using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ROL_PREGUNTA_PVE_LN
    {
        public List<T_MAE_ROL_PREGUNTA_PVE> prd_Search_Rol_Pregunta_Pve(T_MAE_ROL_PREGUNTA_PVE p_Mae_Rol_Pregunta_Pve, int NumPag, int CantRegxPag)
        {
            return new T_MAE_ROL_PREGUNTA_PVE_DA().prd_Search_Rol_Pregunta_Pve(p_Mae_Rol_Pregunta_Pve, NumPag, CantRegxPag);
        }

        public T_MAE_ROL_PREGUNTA_PVE prd_Get_Rol_Pregunta_Pve(string XID_ROL_PREGUNTA_PVE)
        {
            return new T_MAE_ROL_PREGUNTA_PVE_DA().prd_Get_Rol_Pregunta_Pve(XID_ROL_PREGUNTA_PVE);
        }

        public Dictionary<string, object> prd_Insert_Rol_Pregunta_Pve(T_MAE_ROL_PREGUNTA_PVE o_Mae_Rol_Pregunta_Pve)
        {
            return new T_MAE_ROL_PREGUNTA_PVE_DA().prd_Insert_Rol_Pregunta_Pve(o_Mae_Rol_Pregunta_Pve);
        }

        public Dictionary<string, object> prd_Update_Rol_Pregunta_Pve(T_MAE_ROL_PREGUNTA_PVE o_Mae_Rol_Pregunta_Pve)
        {
            return new T_MAE_ROL_PREGUNTA_PVE_DA().prd_Update_Rol_Pregunta_Pve(o_Mae_Rol_Pregunta_Pve);
        }

        public List<T_MAE_ROL_PREGUNTA_PVE> prd_Select_Rol_Pregunta_Pve()
        {
            return new T_MAE_ROL_PREGUNTA_PVE_DA().prd_Select_Rol_Pregunta_Pve();
        }
    }
}
