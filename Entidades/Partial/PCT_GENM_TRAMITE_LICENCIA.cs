using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_TRAMITE_LICENCIA
    {
        [DataMember]
        public string XID_TRAMITE_LICENCIA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Personal Aeronáutica es obligatorio.")]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Licencia es obligatorio.")]
        public string XID_LICENCIA { get; set; }

        [DataMember]
        public string XID_HABILITACION_LIC { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string XID_TIPO_HABILITACION_LIC { get; set; }

        [DataMember]
        public string XFECHA_ENTREGA { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public string DESC_TIPO_LICENCIA { get; set; }


        [DataMember]
        public string DESC_TIPO_TRAMITE_LICENCIA { get; set; }

        [DataMember]
        public string DESC_TIPO_HABILITACION_LIC { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string DESC_GRUPO_TRAMITE_LICENCIA { get; set; }
    }
}
