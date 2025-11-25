using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GENM_EVALUACION_CLINICA
    {
        public T_GENM_EVALUACION_CLINICA() {}
        [DataMember]
        public string XID_EVALUACION_CLINICA { get; set; }
        [DataMember]
        public string XID_FICHA_EXAMEN { get; set; }
        [DataMember]
        public string XID_TIPO_SANGRE { get; set; }
        [DataMember]
        public bool FLG_FICHA_INCOMPLETA { get; set; }
        [DataMember]
        public bool FLG_REVISADO_EXAM { get; set; }
        [DataMember]
        public bool FLG_REVISADO_EVAL { get; set; }
        [DataMember]
        public bool FLG_CALIFICADO { get; set; }
        [DataMember]
        public bool FLG_CORRIGIENDO { get; set; }
        [DataMember]
        public bool FLG_PERFIL_MEDICO_EVALUADOR { get; set; }
        [DataMember]
        public bool FLG_PERFIL_MEDICO_EXAMINADOR { get; set; }
        [DataMember]
        public bool FLG_PERFIL_MEDICO_DGAC { get; set; }
        [DataMember]
        public List<T_GEND_ITEM_EVAL_CLINICA_FICHA> l_T_GEND_ITEM_EVAL_CLINICA_FICHA { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_RESULTADO_EXAMEN> l_T_MAE_TIPO_RESULTADO_EXAMEN_OPC1 { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_RESULTADO_EXAMEN> l_T_MAE_TIPO_RESULTADO_EXAMEN_OPC2 { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_CONTROL_MEDICO> l_T_MAE_TIPO_CONTROL_MEDICO { get; set; }
        [DataMember]
        public List<T_MAE_MEDICO> l_T_MAE_MEDICO_EVALUADOR { get; set; }
        [DataMember]
        public List<T_MAE_MEDICO> l_T_MAE_MEDICO_EXA_ESP { get; set; }
        [DataMember]
        public List<T_GEND_DIENTE_PACIENTE> l_T_GEND_DIENTE_PACIENTE { get; set; }
        [DataMember]
        public List<T_MAE_ESTADO_DIENTE> l_T_MAE_ESTADO_DIENTE { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_SANGRE> l_T_MAE_TIPO_SANGRE { get; set; }

    }
}
