using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{    
    public partial class T_GEND_REFERENCIA_OFICIO_DIRIG
    {
        public T_GEND_REFERENCIA_OFICIO_DIRIG() { }

        [DataMember]
        public string XID_REFERENCIA_OFICIO_DIRIG { get; set; }

        [DataMember]
        public string XID_OFICIO_INSPECCION { get; set; }

        [DataMember]
        public string XCONTACTO { get; set; }

        [DataMember]
        public string XID_INSPECCION { get; set; }
    }
}
