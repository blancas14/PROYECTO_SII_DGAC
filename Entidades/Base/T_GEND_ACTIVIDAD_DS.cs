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
    public partial class T_GEND_ACTIVIDAD_DS : BEEvent
    {
        [DataMember]
        public int ID_ACTIVIDAD_DS { get; set; }

        [DataMember]
        [Display(Name = "Tipo Actividad")]
        [Required]
        public int ID_TIPO_ACTIVIDAD_DS { get; set; }

        [DataMember]
        public int ID_PLAN_VIGI_ANUAL_DS { get; set; }

        [DataMember]
        public int ID_PLAN_VIGILANCIA_DS { get; set; }

        [DataMember]
        [Display(Name = "Fecha Inicio")]
        public DateTime? FECHA_INICIO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Fin")]
        public DateTime? FECHA_FIN { get; set; }

        [DataMember]
        [Display(Name = "Inspector")]
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "El campo {0} es obligatorio.")]
        public int ID_INSPECTOR { get; set; }

        [DataMember]
        public int ID_ESTADO_ACTIVIDAD { get; set; }

        [DataMember]
        [Required]
        public int ID_DIRECCION_COORDINACION { get; set; }

        [DataMember]
        [Required]
        public int ID_MES { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }

        [DataMember]
        [Display(Name = "Tipo Lugar")]
        public int ID_TIPO_LUGAR_DS { get; set; }

        [DataMember]
        [Display(Name = "Observación")]
        public string OBSERVACION { get; set; }

        [DataMember]
        [Display(Name = "Distrito")]
        public int ID_DISTRITO { get; set; }

        [DataMember]
        public bool FLG_CUMPLIDO { get; set; }

        [DataMember]
        //[Required]
        public int ID_GIRO { get; set; }

        [DataMember]
        public int ID_LUGAR { get; set; }

        [DataMember]
        [Display(Name = "Tipo Inspección")]
        public int ID_TIPO_INSPECCION { get; set; }

        [DataMember]
        public int ID_HABILITACION { get; set; }

        [DataMember]
        [Display(Name = "Razón Social")]
        [Required]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_ESTADO_ACTIVIDAD_DS { get; set; }

        [DataMember]
        public string MOTIVO { get; set; }

        [DataMember]
        public List<String> ID_INSPECTOR_OTRO { get; set; }

        [DataMember]
        public int? ID_INSPECTOR_AIR { get; set; }

        [DataMember]
        public int? ID_INSPECTOR_OPS { get; set; }

        [DataMember]
        public string XINSPECTOR_IPM_IPO { get; set; }

    }
}
