using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_MON_EXAM_TEORICO_RPAS_LN
    {
        public List<T_GEND_MON_EXAM_TEORICO_RPAS> prd_Select_Mon_Exam_Teorico_Rpas(string XID_EXAMEN_TEORICO_RPAS_PVE)
        {
            return new T_GEND_MON_EXAM_TEORICO_RPAS_DA().prd_Select_Mon_Exam_Teorico_Rpas(XID_EXAMEN_TEORICO_RPAS_PVE);
        }

        public List<T_GENM_EXAMEN_TEORICO_RPAS_PVE> prd_Search_Examen_Teorico_Rpas_Pve(T_GENM_EXAMEN_TEORICO_RPAS_PVE p_Genm_Examen_Teorico_Rpas_Pve)
        {
            return new T_GEND_MON_EXAM_TEORICO_RPAS_DA().prd_Search_Examen_Teorico_Rpas_Pve(p_Genm_Examen_Teorico_Rpas_Pve);
        }

        public Dictionary<string, object> prd_Switch_Examen_Teorico_Rpas_Pve(T_GEND_MON_EXAM_TEORICO_RPAS o_Gend_Mon_Exam_Teorico_Rpas)
        {
            return new T_GEND_MON_EXAM_TEORICO_RPAS_DA().prd_Switch_Examen_Teorico_Rpas_Pve(o_Gend_Mon_Exam_Teorico_Rpas);
        }

        public Dictionary<string, object> prd_Enable_Examen_Teorico_Rpas_Pve(T_GEND_MON_EXAM_TEORICO_RPAS o_Gend_Mon_Exam_Teorico_Rpas)
        {
            return new T_GEND_MON_EXAM_TEORICO_RPAS_DA().prd_Enable_Examen_Teorico_Rpas_Pve(o_Gend_Mon_Exam_Teorico_Rpas);
        }

        public Dictionary<string, object> prd_Cancel_Examem_Teorico_Rpas_Pve(T_GEND_MON_EXAM_TEORICO_RPAS o_Gend_Mon_Exam_Teorico_Rpas)
        {
            return new T_GEND_MON_EXAM_TEORICO_RPAS_DA().prd_Cancel_Examen_Teorico_Rpas_Pve(o_Gend_Mon_Exam_Teorico_Rpas);
        }

        public Dictionary<string, object> prd_Finish_Examen_Teorico_Rpas_Pve(T_GEND_MON_EXAM_TEORICO_RPAS o_Gend_Mon_Exam_Teorico_Rpas)
        {
            return new T_GEND_MON_EXAM_TEORICO_RPAS_DA().prd_Finish_Examen_Teorico_Rpas_Pve(o_Gend_Mon_Exam_Teorico_Rpas);
        }
    }
}
