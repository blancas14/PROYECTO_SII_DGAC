using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GENM_SOLICITANTE_PERMISO_AUT
    {
        public T_GENM_SOLICITANTE_PERMISO_AUT() { }

        [DataMember]
        public string XID_SOLICITANTE { get; set; }

        [DataMember]
        public string XID_HPERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_PAIS { get; set; }

        [DataMember]
        public string XID_PAIS_TELEFONO { get; set; }

        [DataMember]
        public string XID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string DESC_PAIS { get; set; }

        [DataMember]
        public string DESC_TDOCUMENTO { get; set; }

        [DataMember]
        public string DESC_PAIS_TELEFONO { get; set; }

        /*PERMISO DE VUELO INTERNACIONAL*/
        [DataMember]
        public string XID_PJ_HANDLING { get; set; }
        
    }
}
