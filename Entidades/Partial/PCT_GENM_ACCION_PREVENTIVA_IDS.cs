using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_ACCION_PREVENTIVA_IDS
    {
        public T_GENM_ACCION_PREVENTIVA_IDS() { }

        [DataMember]
        public string XID_ACCION_PREVENTIVA_IDS { get; set; }

        [DataMember]
        public string XID_AERONAVE_IDS { get; set; }

        [DataMember]
        public string XID_CARGO_IDS { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

    }
}
