using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_MONITOREO_EXAM_TEORICO_LN
    {
        public List<T_GEND_MONITOREO_EXAM_TEORICO> prd_Select_Monitoreo_Exam_Teorico(string XID_EXAMEN_TEORICO_PVE)
        {
            return new T_GEND_MONITOREO_EXAM_TEORICO_DA().prd_Select_Monitoreo_Exam_Teorico(XID_EXAMEN_TEORICO_PVE);
        }

        public List<T_GENM_EXAMEN_TEORICO_PVE> prd_Search_Examen_Teorico_Pve(T_GENM_EXAMEN_TEORICO_PVE p_Genm_Examen_Teorico_Pve)
        {
            return new T_GEND_MONITOREO_EXAM_TEORICO_DA().prd_Search_Examen_Teorico_Pve(p_Genm_Examen_Teorico_Pve);
        }

        public Dictionary<string, object> prd_Switch_Examen_Teorico_Pve(T_GEND_MONITOREO_EXAM_TEORICO o_Gend_Monitoreo_Exam_Teorico)
        {
            return new T_GEND_MONITOREO_EXAM_TEORICO_DA().prd_Switch_Examen_Teorico_Pve(o_Gend_Monitoreo_Exam_Teorico);
        }

        public Dictionary<string, object> prd_Auth_Examen_Teorico_Pve(T_GEND_MONITOREO_EXAM_TEORICO o_Gend_Monitoreo_Exam_Teorico)
        {
            return new T_GEND_MONITOREO_EXAM_TEORICO_DA().prd_Auth_Examen_Teorico_Pve(o_Gend_Monitoreo_Exam_Teorico);
        }

        public Dictionary<string, object> prd_Enable_Examen_Teorico_Pve(T_GEND_MONITOREO_EXAM_TEORICO o_Gend_Monitoreo_Exam_Teorico)
        {
            return new T_GEND_MONITOREO_EXAM_TEORICO_DA().prd_Enable_Examen_Teorico_Pve(o_Gend_Monitoreo_Exam_Teorico);
        }

        public Dictionary<string, object> prd_Cancel_Examem_Teorico_Pve(T_GEND_MONITOREO_EXAM_TEORICO o_Gend_Monitoreo_Exam_Teorico)
        {
            return new T_GEND_MONITOREO_EXAM_TEORICO_DA().prd_Cancel_Examen_Teorico_Pve(o_Gend_Monitoreo_Exam_Teorico);
        }

        public Dictionary<string, object> prd_Finish_Examen_Teorico_Pve(T_GEND_MONITOREO_EXAM_TEORICO o_Gend_Monitoreo_Exam_Teorico)
        {
            return new T_GEND_MONITOREO_EXAM_TEORICO_DA().prd_Finish_Examen_Teorico_Pve(o_Gend_Monitoreo_Exam_Teorico);
        }
    }
}
