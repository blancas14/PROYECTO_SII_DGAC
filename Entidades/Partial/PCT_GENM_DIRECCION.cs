using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DIRECCION
    {

        public T_GENM_DIRECCION()
        {
        }

        [DataMember]
        public string TIPO_VIA { get; set; }

        [DataMember]
        public string TIPO_HU { get; set; }

        [DataMember]
        public string XID_DIRECCION_PERSONA_NAT { get; set; }

        [DataMember]
        public string XID_DIRECCION { get; set; }

        [DataMember]
        public string XID_PERSONA_NATURAL { get; set; }

        
        [DataMember]
        [Display(Name = "Tipo Via")]
        public string XID_TIPO_VIA { get; set; }

        [DataMember]
        [Display(Name = "Tipo Zona")]
        public string XID_TIPO_HABILITACION_URBANA { get; set; }

    }
}
