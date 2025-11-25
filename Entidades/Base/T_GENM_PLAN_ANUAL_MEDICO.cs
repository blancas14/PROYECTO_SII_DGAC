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
    public partial class T_GENM_PLAN_ANUAL_MEDICO : BEPaginacion
    {
        [DataMember]
        public int ID_PLAN_ANUAL_MEDICO { get; set; }

        [DataMember]
        public int ID_PLAN_MEDICO { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [Display(Name = "Año")]
        public int ID_ANO { get; set; }

        [DataMember]
        [Display(Name = "Aeródromo")]
        public int ID_AERODROMO { get; set; }

        [DataMember]
        [Display(Name = "Mes")]
        public int ID_MES { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public int ID_TIPO_ACTIVIDAD_DS { get; set; }

        [DataMember]
        public int ID_GIRO { get; set; }

        [DataMember]
        public int ID_HABILITACION { get; set; }

        [DataMember]
        public int ID_EST_PLAN_ANUAL_MEDICO { get; set; }

        [DataMember]
        public bool FLG_PLANIFICADO { get; set; }

        [DataMember]
        public bool FLG_CUMPLIDO { get; set; }

        [DataMember]
        [Display(Name = "Tipo Inspección")]
        public int ID_TIPO_INSPECCION_MEDICO { get; set; }

        [DataMember]
        [Display(Name = "Persona")]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]        
        public int ID_CARGO { get; set; }

        [DataMember]
        public int ID_PLAN_ANUAL_REPROGRAMADO { get; set; }

        [DataMember]
        public int ID_ESTADO_PLAN { get; set; }

        [DataMember]
        [Display(Name = "Observación")]
        public string OBSERVACION { get; set; }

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
