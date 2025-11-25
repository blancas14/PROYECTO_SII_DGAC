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
    public class T_GEND_EVALUACION_PVE_LN
    {
        public List<T_GEND_EVALUACION_PVE> prd_Search_Evaluacion_Pve(T_GEND_EVALUACION_PVE p_Gend_Evaluacion_Pve)
        {
            return new T_GEND_EVALUACION_PVE_DA().prd_Search_Evaluacion_Pve(p_Gend_Evaluacion_Pve);
        }

        public List<T_GEND_EVALUACION_PVE> prd_Search_Banco_Evaluacion_Pve(T_GEND_EVALUACION_PVE p_Gend_Evaluacion_Pve)
        {
            return new T_GEND_EVALUACION_PVE_DA().prd_Search_Banco_Evaluacion_Pve(p_Gend_Evaluacion_Pve);
        }

        public T_GEND_EVALUACION_PVE prd_Get_Evaluacion_Pve(string XID_TURNO_EXAMEN_PVE)
        {
            return new T_GEND_EVALUACION_PVE_DA().prd_Get_Evaluacion_Pve(XID_TURNO_EXAMEN_PVE);
        }

        public Dictionary<string, object> prd_Insert_Evaluacion_Pve(T_GEND_EVALUACION_PVE o_Gend_Evaluacion_Pve)
        {
            return new T_GEND_EVALUACION_PVE_DA().prd_Insert_Evaluacion_Pve(o_Gend_Evaluacion_Pve);
        }

        public Dictionary<string, object> prd_Update_Evaluacion_Pve(T_GEND_EVALUACION_PVE o_Gend_Evaluacion_Pve)
        {
            return new T_GEND_EVALUACION_PVE_DA().prd_Update_Evaluacion_Pve(o_Gend_Evaluacion_Pve);
        }

        public Dictionary<string, object> prd_MoveAll_Evaluacion_Pve(T_GEND_EVALUACION_PVE o_Gend_Evaluacion_Pve)
        {
            return new T_GEND_EVALUACION_PVE_DA().prd_MoveAll_Evaluacion_Pve(o_Gend_Evaluacion_Pve);
        }

        public Dictionary<string, object> prd_RemoveAll_Evaluacion_Pve(T_GEND_EVALUACION_PVE o_Gend_Evaluacion_Pve)
        {
            return new T_GEND_EVALUACION_PVE_DA().prd_RemoveAll_Evaluacion_Pve(o_Gend_Evaluacion_Pve);
        }

        public List<T_GEND_EVALUACION_PVE> prd_Select_Evaluacion_Pve(int ID_TIPO_EXAMEN_PVE)
        {
            return new T_GEND_EVALUACION_PVE_DA().prd_Select_Evaluacion_Pve(ID_TIPO_EXAMEN_PVE);
        }
    }
}
