using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_BANCO_PREGUNTA_PVE_LN
    {
        public List<T_GENM_BANCO_PREGUNTA_PVE> prd_Search_Banco_Pregunta_Pve(T_GENM_BANCO_PREGUNTA_PVE p_Genm_Banco_Pregunta_Pve, int NumPag, int CantRegxPag)
        {
            return new T_GENM_BANCO_PREGUNTA_PVE_DA().prd_Search_Banco_Pregunta_Pve(p_Genm_Banco_Pregunta_Pve, NumPag, CantRegxPag);
        }
        
        public T_GENM_BANCO_PREGUNTA_PVE prd_Get_Banco_Pregunta_Pve(string XID_BANCO_PREGUNTA_PVE)
        {
            return new T_GENM_BANCO_PREGUNTA_PVE_DA().prd_Get_Banco_Pregunta_Pve(XID_BANCO_PREGUNTA_PVE);
        }

        public Dictionary<string, object> prd_Insert_Banco_Pregunta_Pve(T_GENM_BANCO_PREGUNTA_PVE o_Genm_Banco_Pregunta_Pve)
        {
            return new T_GENM_BANCO_PREGUNTA_PVE_DA().prd_Insert_Banco_Pregunta_Pve(o_Genm_Banco_Pregunta_Pve);
        }

        public Dictionary<string, object> prd_Update_Banco_Pregunta_Pve(T_GENM_BANCO_PREGUNTA_PVE o_Genm_Banco_Pregunta_Pve)
        {
            return new T_GENM_BANCO_PREGUNTA_PVE_DA().prd_Update_Banco_Pregunta_Pve(o_Genm_Banco_Pregunta_Pve);
        }
    }
}
