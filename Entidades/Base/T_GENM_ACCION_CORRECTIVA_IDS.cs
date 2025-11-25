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
    public partial class T_GENM_ACCION_CORRECTIVA_IDS
    {
        [DataMember]
        public int ID_ACCION_CORRECTIVA_IDS { get; set; }

        [DataMember]
        public int ID_AERONAVE_IDS { get; set; }

        [DataMember]
        [Display(Name = "Realizo Acción Correctiva")]
        public int ID_CARGO_IDS { get; set; }

        [DataMember]
        [Display(Name = "Cambio / Instalacion Componente")]
        public int ID_SITUACION_IDS { get; set; }

        [DataMember]
        [Display(Name = "Razón Social")]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [Display(Name = "Nº Licencia")]
        public string NRO_LICENCIA { get; set; }

        [DataMember]
        [Display(Name = "Certificado")]
        public string CERTIFICADO { get; set; }

        [DataMember]
        [Display(Name = "Nombre")]
        public string NOMBRE { get; set; }

        [DataMember]
        [Display(Name = "Doc. Referencia")]
        public string DOCUMENTO_REFERENCIA { get; set; }

        [DataMember]
        [Display(Name = "Descripción de la Acción Correctiva")]
        public string OBS_CORRECTIVA_1 { get; set; }

        [DataMember]
        public string OBS_CORRECTIVA_2 { get; set; }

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
