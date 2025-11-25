using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_BANCO_PREG_COMLING_PVE_LN
    {
        public List<T_GENM_BANCO_PREG_COMLING_PVE> prd_Search_Banco_Preg_Comling_Pve(T_GENM_BANCO_PREG_COMLING_PVE p_Genm_Banco_Preg_Comling_Pve, int NumPag, int CantRegxPag)
        {
            return new T_GENM_BANCO_PREG_COMLING_PVE_DA().prd_Search_Banco_Preg_Comling_Pve(p_Genm_Banco_Preg_Comling_Pve, NumPag, CantRegxPag);
        }

        public T_GENM_BANCO_PREG_COMLING_PVE prd_Get_Banco_Preg_Comling_Pve(string XID_BANCO_PREG_COMLING_PVE)
        {
            return new T_GENM_BANCO_PREG_COMLING_PVE_DA().prd_Get_Banco_Preg_Comling_Pve(XID_BANCO_PREG_COMLING_PVE);
        }

        public Dictionary<string, object> prd_Insert_Banco_Preg_Comling_Pve(T_GENM_BANCO_PREG_COMLING_PVE p_Genm_Banco_Preg_Comling_Pve)
        {
            return new T_GENM_BANCO_PREG_COMLING_PVE_DA().prd_Insert_Banco_Preg_Comling_Pve(p_Genm_Banco_Preg_Comling_Pve);
        }

        public Dictionary<string, object> prd_Update_Banco_Preg_Comling_Pve(T_GENM_BANCO_PREG_COMLING_PVE p_Genm_Banco_Preg_Comling_Pve)
        {
            return new T_GENM_BANCO_PREG_COMLING_PVE_DA().prd_Update_Banco_Preg_Comling_Pve(p_Genm_Banco_Preg_Comling_Pve);
        }
    }
}
