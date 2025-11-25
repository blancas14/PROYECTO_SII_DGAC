using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DOCUMENTO
    {
        public T_GENM_DOCUMENTO() { }

        [DataMember]
        public string XDOCUMENTO { get; set; }

        [DataMember]
        public List<T_GENM_DIRECCION_MTC> T_GENM_DIRECCIONES_MTC { get; set; }

        [DataMember]
        public List<T_GENM_COORDINACION_TECNICA> T_GENM_COORDINACION_TECNICAS { get; set; }

        [DataMember]
        public List<T_GENM_GIRO> T_GENM_GIROS { get; set; }

        [DataMember]
        [Display(Name = "Persona Juridica")]
        public string PERSONA_JURIDICA_RZ { get; set; }

        [DataMember]
        public string DIRECCION_MTC { get; set; }

        [DataMember]
        public string COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string GIRO { get; set; }

        [DataMember]
        public string PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public string NOMBRE { get; set; }

    }
}
