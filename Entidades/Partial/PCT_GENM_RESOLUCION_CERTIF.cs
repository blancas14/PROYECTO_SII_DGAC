using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_RESOLUCION_CERTIF
    {
        public T_GENM_RESOLUCION_CERTIF() { }

        [DataMember]
        public string XID_RESOLUCION_CERTIF { get; set; }

        [DataMember]
        public string XID_CERTIFICACION { get; set; }
    }
}
