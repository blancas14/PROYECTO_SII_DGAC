using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_USUARIO_PVE_LN
    {
        public List<T_GENM_PERSONA_NATURAL_PVE> prd_Search_Persona_Natural_Pve(T_GENM_PERSONA_NATURAL_PVE p_Genm_Persona_Natural_Pve, int NumPag, int CantRegxPag)
        {
            return new T_GENM_USUARIO_PVE_DA().prd_Search_Persona_Natural_Pve(p_Genm_Persona_Natural_Pve, NumPag, CantRegxPag);
        }

        public T_GENM_PERSONA_NATURAL_PVE prd_Get_Persona_Natural_Pve(string XID_PERSONA_NATURAL_PVE)
        {
            return new T_GENM_USUARIO_PVE_DA().prd_Get_Persona_Natural_Pve(XID_PERSONA_NATURAL_PVE);
        }

        public Dictionary<string, object> prd_Insert_Persona_Natural_Pve(T_GENM_PERSONA_NATURAL_PVE o_Genm_Persona_Natural_Pve)
        {
            return new T_GENM_USUARIO_PVE_DA().prd_Insert_Persona_Natural_Pve(o_Genm_Persona_Natural_Pve);
        }

        public Dictionary<string, object> prd_Update_Persona_Natural_Pve(T_GENM_PERSONA_NATURAL_PVE o_Genm_Persona_Natural_Pve)
        {
            return new T_GENM_USUARIO_PVE_DA().prd_Update_Persona_Natural_Pve(o_Genm_Persona_Natural_Pve);
        }

        public List<T_GENM_USUARIO_PVE> prd_Select_Usuario_Pve(string NOMBRE_COMPLETO)
        {
            return new T_GENM_USUARIO_PVE_DA().prd_Select_Usuario_Pve(NOMBRE_COMPLETO);
        }

        public T_GENM_USUARIO_PVE prd_Get_Or_New_Usuario_Pve(T_GENM_PERSONA_NATURAL_PVE p_Genm_Persona_Natural_Pve)
        {
            return new T_GENM_USUARIO_PVE_DA().prd_Get_Or_New_Usuario_Pve(p_Genm_Persona_Natural_Pve);
        }
    }
}
