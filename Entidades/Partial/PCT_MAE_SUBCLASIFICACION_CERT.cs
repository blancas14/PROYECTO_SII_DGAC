using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_SUBCLASIFICACION_CERT
    {
        public T_MAE_SUBCLASIFICACION_CERT() { }

        [DataMember]
        public string XID_SUBCLASIFICACION_CERT { get; set; }

        [DataMember]
        public string XID_SUBCLASIFICA_CERT_GIRO { get; set; }
    }
}
