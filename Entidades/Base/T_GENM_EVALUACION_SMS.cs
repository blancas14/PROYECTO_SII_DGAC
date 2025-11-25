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
    public partial class T_GENM_EVALUACION_SMS
    {
        [DataMember]
        public int ID_EVALUACION_SMS { get; set; }

        [DataMember]
        [Display(Name = "Empresa")]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_AERODROMO { get; set; }

        [DataMember]
        [Display(Name = "Coordinación Técnica")]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        [Display(Name = "Fecha de la evaluación")]
        public DateTime FECHA_EVALUACION { get; set; }

        [DataMember]
        [Display(Name = "Referencia(s) de aprobación/certificación")]
        public string CERTIFICACION { get; set; }

        [DataMember]
        [Display(Name = "Revisión del SMS o del Manual SM")]
        public string REVISION { get; set; }

        [DataMember]
        [Display(Name = "Alcance de la evaluación")]
        public string ALCANCE_EVALUACION { get; set; }

        [DataMember]
        [Display(Name = "Referencia de la evaluación")]
        public string REFERENCIA_EVALUACION { get; set; }

        [DataMember]
        public string LATITUD_GD { get; set; }

        [DataMember]
        public string LONGITUD_GD { get; set; }

        [DataMember]
        public string LATITUD_GMS { get; set; }

        [DataMember]
        public string LONGITUD_GMS { get; set; }

        [DataMember]
        public string NUMERO_GEN { get; set; }

        [DataMember]
        public string ANIO_GEN { get; set; }

        [DataMember]
        [Display(Name = "Activo?")]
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
