using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PROPIETARIO_RPAS
    {
        [DataMember]
        public string XID_PROPIETARIO_RPAS { get; set; }

        [DataMember]
        public string XID_PAIS { get; set; }
    }
}
