using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_FIRMA_LIC
    {
        [DataMember]
        public string XID_FIRMA_LIC { get; set; }

        [DataMember]
        public string PERSONA_NATURAL { get; set; }

        [DataMember]
        public string CARGO { get; set; }

        [DataMember]
        public string NUMERO_DOCUMENTO { get; set; }
    }
}
