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
    public partial class T_GENM_EVALUACION_LIC : BEPaginacion
    {
        [DataMember]
        public int ID_EVALUACION_LIC { get; set; }

        [DataMember]
        public int ID_LICENCIA { get; set; }

        [DataMember]
        public int ID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        [Display(Name = "Evaluación")]
        public int ID_TIPO_EVALUACION_LIC { get; set; }

        [DataMember]
        [Display(Name = "Fecha Actualización")]// Antes [Display(Name = "Fecha Actualización:")]
        public DateTime? FECHA_EXPEDICION { get; set; }
        
        [DataMember]
        [Display(Name = "Fecha de Vencimiento o Próxima Evaluación")]
        public DateTime? FECHA_VENCIMIENTO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Evaluación")]
        public DateTime? FECHA_PROX_EVALUACION { get; set; }

        [DataMember]
        [Display(Name = "Fecha de Vencimiento de Prórroga de Evaluación")]
        public DateTime? FECHA_PRORROGA { get; set; }
                
        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        [Display(Name = "Activo?")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public bool FLG_HISTORICO { get; set; } 

        [DataMember]
        public bool FLG_SUSPENCION { get; set; }

        [DataMember]
        public string FECHA_EVALUACION { get; set; }

        [DataMember]
        public int ID_TIPO_LICENCIA { get; set; }
    }
}
