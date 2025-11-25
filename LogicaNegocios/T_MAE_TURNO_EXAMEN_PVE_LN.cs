using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilFactoria;

namespace LogicaNegocios
{
    public class T_MAE_TURNO_EXAMEN_PVE_LN
    {
        public List<T_MAE_TURNO_EXAMEN_PVE> prd_Search_Turno_Examen_Pve(T_MAE_TURNO_EXAMEN_PVE p_Mae_Turno_Examen_Pve, int NumPag, int CantRegxPag)
        {
            return new T_MAE_TURNO_EXAMEN_PVE_DA().prd_Search_Turno_Examen_Pve(p_Mae_Turno_Examen_Pve, NumPag, CantRegxPag);
        }

        public T_MAE_TURNO_EXAMEN_PVE prd_Get_Turno_Examen_Pve(string XID_TURNO_EXAMEN_PVE)
        {
            return new T_MAE_TURNO_EXAMEN_PVE_DA().prd_Get_Turno_Examen_Pve(XID_TURNO_EXAMEN_PVE);
        }

        public Dictionary<string, object> prd_Insert_Turno_Examen_Pve(T_MAE_TURNO_EXAMEN_PVE o_Mae_Turno_Examen_Pve)
        {
            return new T_MAE_TURNO_EXAMEN_PVE_DA().prd_Insert_Turno_Examen_Pve(o_Mae_Turno_Examen_Pve);
        }

        public Dictionary<string, object> prd_Update_Turno_Examen_Pve(T_MAE_TURNO_EXAMEN_PVE o_Mae_Turno_Examen_Pve)
        {
            return new T_MAE_TURNO_EXAMEN_PVE_DA().prd_Update_Turno_Examen_Pve(o_Mae_Turno_Examen_Pve);
        }

        public List<T_MAE_TURNO_EXAMEN_PVE> prd_Select_Turno_Examen_Pve(int ID_TIPO_EXAMEN_PVE)
        {
            return new T_MAE_TURNO_EXAMEN_PVE_DA().prd_Select_Turno_Examen_Pve(ID_TIPO_EXAMEN_PVE);
        }

        public List<T_MAE_TURNO_EXAMEN_PVE> prd_Listar_Turno_Examen_Pve(int ID_TIPO_EXAMEN_PVE)
        {
            return new T_MAE_TURNO_EXAMEN_PVE_DA().prd_Listar_Turno_Examen_Pve(ID_TIPO_EXAMEN_PVE);
        }
    }
}
