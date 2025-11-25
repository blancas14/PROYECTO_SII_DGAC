using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ARCHIVO_NOTAM
    {
        public T_GEND_ARCHIVO_NOTAM() { }

        [DataMember]
        public string XID_ARCHIVO_NOTAM { get; set; }
    }
}
