using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_EVALUACION_CLINICA
    {
        [DataMember]
        public int ID_EVALUACION_CLINICA { get; set; }
        [DataMember]
        public int ID_FICHA_EXAMEN { get; set; }
        [DataMember]
        [Display(Name = "37. Talla (m)")]
        public string TALLA { get; set; }
        [DataMember]
        [Display(Name = "38. Peso (kg)")]
        public string PESO { get; set; }
        [DataMember]
        [Display(Name = "39. I.M.C.")]
        public string IMC { get; set; }
        [DataMember]
        [Display(Name = "40. Temperatura (°C)")]
        public string TEMPERATURA { get; set; }
        [DataMember]
        public string AD_500 { get; set; }
        [DataMember]
        public string AI_500 { get; set; }
        [DataMember]
        public string AD_1000 { get; set; }
        [DataMember]
        public string AI_1000 { get; set; }
        [DataMember]
        public string AD_2000 { get; set; }
        [DataMember]
        public string AI_2000 { get; set; }
        [DataMember]
        public string AD_3000 { get; set; }      
        [DataMember]
        public string AI_3000 { get; set; }
        [DataMember]
        [Display(Name = "O D")]
        public string VL_OD { get; set; }
        [DataMember]
        [Display(Name = "O I")]
        public string VL_OI { get; set; }
        [DataMember]
        [Display(Name = "CORR D")]
        public string VL_CORR_D { get; set; }
        [DataMember]
        [Display(Name = "CORR I")]
        public string VL_CORR_I { get; set; }
        [DataMember]
        [Display(Name = "RE D")]
        public string RE_D { get; set; }
        [DataMember]
        [Display(Name = "RE I")]
        public string RE_I { get; set; }
        [DataMember]
        [Display(Name = "CX D")]
        public string VC_CX_D { get; set; }
        [DataMember]
        [Display(Name = "CX I")]
        public string VC_CX_I { get; set; }
        [DataMember]
        [Display(Name = "CORR D")]
        public string VC_CORR_D { get; set; }
        [DataMember]
        [Display(Name = "CORR I")]
        public string VC_CORR_I { get; set; }
        [DataMember]
        [Display(Name = "SIN CORRECCIÓN")]
        public string VP_S_CORR { get; set; }
        [DataMember]
        [Display(Name = "CON CORRECCIÓN")]
        public string VP_C_CORR { get; set; }      
        [DataMember]
        public string OBS_GEN_OFTALMOLOGIA { get; set; }
        [DataMember]
        public string PA_S_SIS { get; set; }
        [DataMember]
        public string PA_S_DIA { get; set; }
        [DataMember]
        public string PA_DC_SIS { get; set; }
        [DataMember]
        public string PA_DC_DIA { get; set; }
        [DataMember]
        public int ID_TIPO_SANGRE { get; set; }
        [DataMember]
        [Display(Name = "96. Examenes especiales adicionales indicados")]
        public string EXAM_ESPE_ADICIONALES { get; set; }
        [DataMember]
        [Display(Name = "97. Observaciones")]
        public string OBSERVACIONES_GENERALES { get; set; }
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
