using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ACCION_VUELO
    {
        public T_GEND_ACCION_VUELO() { }

        [DataMember]
        public string XID_ACCION_VUELO { get; set; }

        [DataMember]
        public string XID_ACCION { get; set; }

        [DataMember]
        public string XID_VUELO_PERTUBADOR { get; set; }
    }
}
