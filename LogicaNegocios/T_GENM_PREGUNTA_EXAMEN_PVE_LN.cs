using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PREGUNTA_EXAMEN_PVE_LN
    {
        public T_GENM_PREGUNTA_EXAMEN_PVE prd_Get_Pregunta_Examen_Pve(string XID_PREGUNTA_EXAMEN_PVE)
        {
            return new T_GENM_PREGUNTA_EXAMEN_PVE_DA().prd_Get_Pregunta_Examen_Pve(XID_PREGUNTA_EXAMEN_PVE);
        }

        public Dictionary<string, object> prd_Insert_Pregunta_Examen_Pve(T_GENM_PREGUNTA_EXAMEN_PVE o_Genm_Pregunta_Examen_Pve)
        {
            return new T_GENM_PREGUNTA_EXAMEN_PVE_DA().prd_Insert_Pregunta_Examen_Pve(o_Genm_Pregunta_Examen_Pve);
        }

        public Dictionary<string, object> prd_Update_Pregunta_Examen_Pve(T_GENM_PREGUNTA_EXAMEN_PVE o_Genm_Pregunta_Examen_Pve)
        {
            return new T_GENM_PREGUNTA_EXAMEN_PVE_DA().prd_Update_Pregunta_Examen_Pve(o_Genm_Pregunta_Examen_Pve);
        }
    }
}
