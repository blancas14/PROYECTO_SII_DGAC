using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_EVALUADOR_PVE_LN
    {
        public List<T_GENM_EVALUADOR_PVE> prd_Search_Evaluador_Pve(T_GENM_EVALUADOR_PVE p_Genm_Evaluador_Pve, int NumPag, int CantRegxPag)
        {
            return new T_GENM_EVALUADOR_PVE_DA().prd_Search_Evaluador_Pve(p_Genm_Evaluador_Pve, NumPag, CantRegxPag);
        }

        public T_GENM_EVALUADOR_PVE prd_Get_Evaluador_Pve(string XID_EVALUADOR_PVE)
        {
            return new T_GENM_EVALUADOR_PVE_DA().prd_Get_Evaluador_Pve(XID_EVALUADOR_PVE);
        }

        public Dictionary<string, object> prd_Insert_Evaluador_Pve(T_GENM_EVALUADOR_PVE o_Genm_Evaluador_Pve)
        {
            return new T_GENM_EVALUADOR_PVE_DA().prd_Insert_Evaluador_Pve(o_Genm_Evaluador_Pve);
        }

        public Dictionary<string, object> prd_Update_Evaluador_Pve(T_GENM_EVALUADOR_PVE o_Genm_Evaluador_Pve)
        {
            return new T_GENM_EVALUADOR_PVE_DA().prd_Update_Evaluador_Pve(o_Genm_Evaluador_Pve);
        }

        public List<T_GENM_EVALUADOR_PVE> prd_Select_Evaluador_Pve()
        {
            return new T_GENM_EVALUADOR_PVE_DA().prd_Select_Evaluador_Pve();
        }

        public List<T_GENM_TRABAJADOR> prd_Select_Trabajador(string NOMBRE_COMPLETO)
        {
            return new T_GENM_EVALUADOR_PVE_DA().prd_Select_Trabajador(NOMBRE_COMPLETO);
        }

        public T_GENM_EVALUADOR_PVE prd_Get_Evaluador_Pve_Por_User(string XID_USUARIO)
        {
            return new T_GENM_EVALUADOR_PVE_DA().prd_Get_Evaluador_Pve_Por_User(XID_USUARIO);
        }
    }
}
