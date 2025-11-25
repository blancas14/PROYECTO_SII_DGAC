using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_CALLE_AERODROMO
    {
        [DataMember]
        public string XID_CALLE_AERODROMO { get; set; }
        [DataMember]
        public string XID_AERODROMO { get; set; }

    }
}
