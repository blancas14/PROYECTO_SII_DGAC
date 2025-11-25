using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_EVALUACION_COMLING_PVE_LN
    {
        public List<T_GENM_EVALUACION_COMLING_PVE> prd_Search_Evaluacion_Comling_Pve(T_GENM_EVALUACION_COMLING_PVE p_Genm_Evaluacion_Comling_Pve, int NumPag, int CantRegxPag)
        {
            return new T_GENM_EVALUACION_COMLING_PVE_DA().prd_Search_Evaluacion_Comling_Pve(p_Genm_Evaluacion_Comling_Pve, NumPag, CantRegxPag);
        }

        public T_GENM_EVALUACION_COMLING_PVE prd_Get_Evaluacion_Comling_Pve(string XID_EVALUACION_COMLING_PVE)
        {
            return new T_GENM_EVALUACION_COMLING_PVE_DA().prd_Get_Evaluacion_Comling_Pve(XID_EVALUACION_COMLING_PVE);
        }

        public Dictionary<string, object> prd_Update_Evaluacion_Comling_Pve(T_GENM_EVALUACION_COMLING_PVE o_Genm_Evaluacion_Comling_Pve)
        {
            return new T_GENM_EVALUACION_COMLING_PVE_DA().prd_Update_Evaluacion_Comling_Pve(o_Genm_Evaluacion_Comling_Pve);
        }
        public List<T_GENM_EVALUACION_COMLING_PVE> prd_Bandeja_Evaluacion_Comling_Pve(T_GENM_EVALUACION_COMLING_PVE p_Genm_Evaluacion_Comling_Pve, int NumPag, int CantRegxPag)
        {
            return new T_GENM_EVALUACION_COMLING_PVE_DA().prd_Bandeja_Evaluacion_Comling_Pve(p_Genm_Evaluacion_Comling_Pve, NumPag, CantRegxPag);
        }

        public string prd_Get_Resultados_Comling_Pve(string XID_EVALUACION_COMLING_PVE)
        {
            return new T_GENM_EVALUACION_COMLING_PVE_DA().prd_Get_Resultados_Comling_Pve(XID_EVALUACION_COMLING_PVE);
        }
        

    }
}
