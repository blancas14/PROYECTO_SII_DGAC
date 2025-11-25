using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_DOCUMENTACION_RPAS
    {
        [DataMember]
        public string XID_ADJUNTO_RPAS { get; set; }
        [DataMember]
        public string XID_SOLICITUD_RPAS { get; set; }
        [DataMember]
        public string XID_DOCUMENTACION { get; set; }
    }
}
