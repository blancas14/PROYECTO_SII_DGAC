using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_VERSION_EXAMEN_PVE_LN
    {
        public List<T_GENM_VERSION_EXAMEN_PVE> prd_Search_Version_Examen_Pve(T_GENM_VERSION_EXAMEN_PVE p_Genm_Version_Examen_Pve)
        {
            return new T_GENM_VERSION_EXAMEN_PVE_DA().prd_Search_Version_Examen_Pve(p_Genm_Version_Examen_Pve);
        }

        public T_GENM_VERSION_EXAMEN_PVE prd_Get_Version_Examen_Pve(string XID_VERSION_EXAMEN_PVE)
        {
            return new T_GENM_VERSION_EXAMEN_PVE_DA().prd_Get_Version_Examen_Pve(XID_VERSION_EXAMEN_PVE);
        }

        public Dictionary<string, object> prd_Insert_Version_Examen_Pve(T_GENM_VERSION_EXAMEN_PVE o_Genm_Version_Examen_Pve)
        {
            return new T_GENM_VERSION_EXAMEN_PVE_DA().prd_Insert_Version_Examen_Pve(o_Genm_Version_Examen_Pve);
        }

        public Dictionary<string, object> prd_Update_Version_Examen_Pve(T_GENM_VERSION_EXAMEN_PVE o_Genm_Version_Examen_Pve)
        {
            return new T_GENM_VERSION_EXAMEN_PVE_DA().prd_Update_Version_Examen_Pve(o_Genm_Version_Examen_Pve);
        }

        public Dictionary<string, object> prd_Lock_Version_Examen_Pve(T_GENM_VERSION_EXAMEN_PVE o_Genm_Version_Examen_Pve)
        {
            return new T_GENM_VERSION_EXAMEN_PVE_DA().prd_Lock_Version_Examen_Pve(o_Genm_Version_Examen_Pve);
        }
    }
}
