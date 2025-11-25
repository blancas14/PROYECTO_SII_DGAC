using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_EXAMEN_TEORICO_RPAS_PVE_LN
    {
        public List<T_GENM_EXAMEN_TEORICO_PVE> prd_Search_Examen_Teorico_Pve(T_GENM_EXAMEN_TEORICO_PVE p_Genm_Examen_Teorico_Pve, int NumPag, int CantRegxPag)
        {
            return new T_GENM_EXAMEN_TEORICO_PVE_DA().prd_Search_Examen_Teorico_Pve(p_Genm_Examen_Teorico_Pve, NumPag, CantRegxPag);
        }
        
        public T_GENM_EXAMEN_TEORICO_RPAS_PVE prd_Get_Examen_Teorico_Rpas_Pve(string XID_EXAMEN_TEORICO_PVE)
        {
            return new T_GENM_EXAMEN_TEORICO_RPAS_PVE_DA().prd_Get_Examen_Teorico_Rpas_Pve(XID_EXAMEN_TEORICO_PVE);
        }

        //public Dictionary<string, object> prd_Insert_Examen_Teorico_Pve(T_GENM_EXAMEN_TEORICO_PVE o_Genm_Examen_Teorico_Pve)
        //{
        //    return new T_GENM_EXAMEN_TEORICO_PVE_DA().prd_Insert_Examen_Teorico_Pve(o_Genm_Examen_Teorico_Pve);
        //}

        public List<T_GENM_EXAMEN_TEORICO_PVE> prd_Select_Examen_Teorico_Pve(string XID_USUARIO_PVE, string XID_CATEGORIA_PVE)
        {
            return new T_GENM_EXAMEN_TEORICO_PVE_DA().prd_Select_Examen_Teorico_Pve(XID_USUARIO_PVE, XID_CATEGORIA_PVE);
        }

        public List<T_GENM_EXAMEN_TEORICO_PVE> prd_Search_Preparar_Examen(T_GENM_EXAMEN_TEORICO_PVE p_Genm_Examen_Teorico_Pve, int NumPag, int CantRegxPag)
        {
            return new T_GENM_EXAMEN_TEORICO_PVE_DA().prd_Search_Preparar_Examen(p_Genm_Examen_Teorico_Pve, NumPag, CantRegxPag);
        }
    }
}
