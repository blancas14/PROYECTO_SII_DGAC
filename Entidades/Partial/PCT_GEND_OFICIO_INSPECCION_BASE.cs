using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_OFICIO_INSPECCION_BASE
    {
        public T_GEND_OFICIO_INSPECCION_BASE() { }

        [DataMember]
        public string XID_OFICIO_INSPECCION_BASE { get; set; }

        [DataMember]
        public string XID_INSPECCION_BASE { get; set; }

        [DataMember]
        public string XID_OFICIO_INSPECCION { get; set; }

        [DataMember]
        public string XID_OFICIO_INSPECCION_BASE_REF { get; set; }
    }
}
