using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PROGRAMACION_EVALUACION_LN
    {
        public T_GENM_PROGRAMACION_EVALUACION prd_sel_programa_eval(string Index, int Id_Coordinacion_Tecnica)
        {
            return new T_GENM_PROGRAMACION_EVALUACION_DA().prd_sel_programa_eval(Index, Id_Coordinacion_Tecnica);
        }
        public List<T_GENM_GIRO> prd_pj_giro_programa_eval(int Id_Persona_Juridica, int Id_Coordinacion_Tecnica)
        {
            return new T_GENM_PROGRAMACION_EVALUACION_DA().prd_pj_giro_programa_eval(Id_Persona_Juridica, Id_Coordinacion_Tecnica);
        }
        public List<T_MAE_TIPO_INSPECCION> prd_lista_tip_ins_cordi(string COORDINACION_TEC, string Motivo_inspeccion, int ID_GIRO)
        {
            return new T_GENM_PROGRAMACION_EVALUACION_DA().prd_lista_tip_ins_cordi(COORDINACION_TEC, Motivo_inspeccion, ID_GIRO);
        }
        public Dictionary<string, object> prd_inserta_orden_evaluacion(T_GENM_PROGRAMACION_EVALUACION o_Actividad)
        {
            return new T_GENM_PROGRAMACION_EVALUACION_DA().prd_inserta_orden_evaluacion(o_Actividad);
        }
    }
}
