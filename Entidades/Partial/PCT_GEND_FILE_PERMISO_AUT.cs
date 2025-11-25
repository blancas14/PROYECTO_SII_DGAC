using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_FILE_PERMISO_AUT
    {
        public T_GEND_FILE_PERMISO_AUT() { }

        [DataMember]
        public string XID_FILE_PERMISO_AUT { get; set; }

        [DataMember]
        public string XID_PERMISO_VUELO { get; set; }
        [DataMember]
        public string XID_TIPO_ADJUNTO_AUT { get; set; }
    }
}
