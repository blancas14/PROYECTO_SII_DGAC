using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_ITEM_EVAL_CLINICA_FICHA
    {
        [DataMember]
        public int ID_ITEM_EVAL_CLINICA_FICHA { get; set; }
        [DataMember]
        public int ID_FICHA_EXAMEN { get; set; }
        [DataMember]
        public int ID_EVALUACION_CLINICA { get; set; }
        [DataMember]
        public int ID_ITEM_EVALUACION_CLINICA { get; set; }
        [DataMember]
        public int ID_TIPO_RESULTADO_EXAMEN { get; set; }
        [DataMember]
        public string OBSERVACIONES { get; set; }
        [DataMember]
        public int ID_TIPO_CONTROL_MEDICO { get; set; }
        [DataMember]
        public int ID_MEDICO_EXA_ESP { get; set; }
        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}
