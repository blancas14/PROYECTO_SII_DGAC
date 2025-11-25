using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_FASE_SUCESO
    {
        public T_GEND_FASE_SUCESO() { }

        [DataMember]
        public string XID_FASE_SUCESO { get; set; }

        [DataMember]
        public string XID_FASE_VUELO { get; set; }

        [DataMember]
        public string XID_SUCESO_NO { get; set; }
    }
}
