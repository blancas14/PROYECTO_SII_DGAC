using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ARCHIVO_USER_IDE
    {
        public T_GEND_ARCHIVO_USER_IDE()
        {
        }

        [DataMember]
        public string XID_ARCHIVO_USER_IDE { get; set; }

        [DataMember]
        public string XID_INS_EMPRESA_IDE { get; set; }
    }
}
