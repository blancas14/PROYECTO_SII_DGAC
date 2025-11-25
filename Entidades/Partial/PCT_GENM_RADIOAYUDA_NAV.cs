using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_RADIOAYUDA_NAV
    {
        public T_GENM_RADIOAYUDA_NAV() { }
        [DataMember]
        public string XID_RADIOAYUDA_NAV { get; set; }
        [DataMember]
        public string XID_AERODROMO { get; set; }
    }
}
