using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_PERMISO_OPS
    {
        public T_GEND_PERMISO_OPS() { }

        [DataMember]
        public string XID_PERMISO_OPS { get; set; }

        [DataMember]
        public string XID_CARPETA_DGAC { get; set; }

        [DataMember]
        public string XID_PERMISO_CARPETA { get; set; }
    }
}
