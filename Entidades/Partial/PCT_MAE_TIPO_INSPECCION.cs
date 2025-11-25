using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_INSPECCION
    {
        public T_MAE_TIPO_INSPECCION() { }

        [DataMember]
        public string GIRO { get; set; }

        [DataMember]
        public List<T_GENM_GIRO> T_GENM_GIROS { get; set; }

        [DataMember]
        public List<T_GENM_COORDINACION_TECNICA> T_GENM_COORDINACION_TECNICAS { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Giro")]
        public List<int> ID_GIRO { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Coordinación Tecnica")]
        public List<int> ID_COORDINACION_TECNICAS { get; set; }

        [DataMember]
        public string XTIPOINSPECCION { get; set; }

        [DataMember]
        public string XID_GIRO { get; set; }

        [DataMember]
        public string XID_COORDITECGIRO_TIPINSPEC { get; set; }
        
        [DataMember]
        public string XID_COORDINACIONTEC_GIRO { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }
        
        [DataMember]
        public List<T_MAE_MOTIVO_INSPECCION> T_MAE_MOTIVO_INSPECCIONES { get; set; }


        [DataMember]
        [Required]
        [Display(Name = "Motivo Inspección")]
        public List<int> ID_MOTIVO_INSPECCION { get; set; }

        [DataMember]
        public int T_PROGRAMADO { get; set; }

        [DataMember]
        public int T_PLANIFICADO { get; set; }

        [DataMember]
        public int T_CUMPLIDO { get; set; }

        [DataMember]
        public int ID_ESTADO_PLAN_VIGI_ANUALDS { get; set; }

        [DataMember]
        public int ID_MES { get; set; }

        [DataMember]
        [Display(Name = "Tiene una Lista de Verificación?")]
        public bool FLG_HABILITADO { get; set; }

        [DataMember]
        [Display(Name = "Es una Inspección Base?")]
        public bool FLG_BASE { get; set; }

        [DataMember]
        public int ID_MOTIVO_INSPECCIONES { get; set; }

    }
}
