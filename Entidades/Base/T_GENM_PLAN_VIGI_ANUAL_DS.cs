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
    public partial class T_GENM_PLAN_VIGI_ANUAL_DS : BEPaginacion
    {
        [DataMember]
        [Display(Name = "Descripción")]
        public int ID_PLAN_VIGI_ANUAL_DS { get; set; }
        [DataMember]
        public int ID_PLAN_VIGILANCIA_DS { get; set; }
        [DataMember]
        public int ID_ANO { get; set; }
        [DataMember]
        public int ID_DIRECCION_COORDINACION { get; set; }
        [DataMember]
        [Display(Name = "Mes")]
        public int ID_MES { get; set; }
        [Display(Name = "Ciudad")]
        public int ID_CIUDAD { get; set; }
        [DataMember]
        public bool FLG_NACIONAL { get; set; }
        [DataMember]
        [Display(Name = "Tipo Lugar")]
        public int ID_TIPO_LUGAR_DS { get; set; }
        [DataMember]
        public int ID_ESTADO_PLAN_VIGI_ANUALDS { get; set; }
        [DataMember]
        public bool FLG_PLANIFICADO { get; set; }
        [DataMember]
        public bool FLG_CUMPLIDO { get; set; }
        [DataMember]
        public int ID_COORDITECGIRO_TIPINSPEC { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Inspección")]
        public int ID_TIPO_INSPECCION { get; set; }
        [DataMember]
        public int ID_COORDINACIONTEC_GIRO { get; set; }
        [DataMember]
        public int ID_GIRO { get; set; }
        [DataMember]
        public int ID_LUGAR { get; set; }
        [DataMember]
        public string ID_DISTRITO { get; set; }
        [DataMember]
        public int ID_TIPO_ACTIVIDAD_DS { get; set; }
        [DataMember]
        public int ID_HABILITACION { get; set; }
        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public bool FLG_REPROGRAMADO { get; set; }
        [DataMember]
        [Display(Name = "Observación")]
        public string OBSERVACION_REPROGRAMADO { get; set; }
        [DataMember]
        public int ID_PLAN_VIGI_ANUAL_DS_REP { get; set; }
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
        [DataMember]
        public int ID_ACTIVIDAD_PLANIFICADO { get; set; }
        [DataMember]
        public int ID_INSPECCION_CUMPLIDO { get; set; }
        [DataMember]
        public int ID_AERODROMO { get; set; }
        [DataMember]
        public int ID_HELIPUERTO { get; set; }
        [DataMember]
        public int ID_ESTADO_ACTIVIDAD_DS { get; set; }
        [DataMember]
        public int ID_TIPO_INSPECTOR { get; set; }
        
    }
}
