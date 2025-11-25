using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_RES_EVAL_EXAMEN : BEPaginacion 
    {
        [DataMember]
        public int ID_RES_EVAL_EXAMEN { get; set; }

        [DataMember]
        public string FLG_EVALUACION { get; set; }

        [DataMember]
        public string EVAL_NRO_FICHA { get; set; }

        [DataMember]
        [Display(Name = "Local Centro Médico")]
        public int ID_LOCAL_MEDICO { get; set; }

        [DataMember]
        [Display(Name = "Tipo de Evaluación")]
        public int ID_TIPO_MOTIVO_EVA_LIC { get; set; }

        [DataMember]
        [Display(Name = "Clase")]
        public int ID_TIPO_CLASE { get; set; }

        [DataMember]
        public int ID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public int ID_RESTRICCION_MEDICA { get; set; }

        [DataMember]
        public string NUM_HISTORIA_CLINICA { get; set; }

        [DataMember]
        public DateTime FEC_EVALUACION { get; set; }

        [DataMember]
        public string OBS_EVALUACION { get; set; }

        [DataMember]
        public string OBS_ALERGIA { get; set; }

        [DataMember]
        public string OBS_SANIDAD { get; set; }

        [DataMember]
        public string PAC_TALLA { get; set; }

        [DataMember]
        public string PAC_PESO { get; set; }

        [DataMember]
        public int ID_MEDICO_EVALUADOR { get; set; }

        [DataMember]
        public DateTime FEC_VENCIMIENTO { get; set; }

        [DataMember]        
        public string ESTADO_EVALUACION_MEDICA { get; set; }

        [DataMember]
        [Display(Name = "Observación")]
        public string DESCRIPCION_SITUACION_ESTADO { get; set; }

        [DataMember]
        public int ID_PACIENTE { get; set; }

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

        [DataMember]
        [Display(Name = "Resultado de la Evaluación")]
        public int ID_RESULTADO_EVALUACION { get; set; }

        [DataMember]
        [Display(Name = "Tipo de documento")]
        public int ID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "Fecha de Evaluación")]
        public string XFEC_EVALUACION { get; set; }

        [DataMember]
        [Display(Name = "Fecha de Vencimiento")]
        public string XFEC_VENCIMIENTO { get; set; }

        [DataMember]
        [Display(Name = "IMC ")]
        public int IMC { get; set; }

        [DataMember]
        [Display(Name = "IMC ")]
        public double MASA_CORPORAL { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string DESC_RESULTADO_EVALUACION { get; set; }

        [DataMember]
        public string DESC_TIPO_CLASE { get; set; }

        [DataMember]
        public string DESC_TIPO_MOTIVO_EVA_LIC { get; set; }
    }
}
