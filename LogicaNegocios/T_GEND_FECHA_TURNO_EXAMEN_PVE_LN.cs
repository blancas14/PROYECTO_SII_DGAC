using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GEND_FECHA_TURNO_EXAMEN_PVE_LN
    {
        public List<T_GEND_FECHA_TURNO_EXAMEN_PVE> prd_Search_Fecha_Turno_Examen_Pve(T_GEND_FECHA_TURNO_EXAMEN_PVE p_Genm_Fecha_Turno_Examen_Pve, string StartDate, string EndDate)
        {
            return new T_GEND_FECHA_TURNO_EXAMEN_PVE_DA().prd_Search_Fecha_Turno_Examen_Pve(p_Genm_Fecha_Turno_Examen_Pve, StartDate, EndDate);
        }

        public Dictionary<string, object> prd_Insert_Programacion_Exam_Pve(T_AUX_PROGRAMACION_EXAM_PVE o_Aux_Programacion_Exam_Pve)
        {
            return new T_GEND_FECHA_TURNO_EXAMEN_PVE_DA().prd_Insert_Programacion_Exam_Pve(o_Aux_Programacion_Exam_Pve);
        }
    }
}
