using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_OCURRENCIA_RAI
    {
        public T_GEND_OCURRENCIA_RAI() { }

        [DataMember]
        public string XID_OCURRENCIA_RAI { get; set; }

        [DataMember]
        public string XID_DATOS_RAI { get; set; }

        [DataMember]
        public string XID_TIPO_OCURRENCIA_RAI { get; set; }
    }
}
