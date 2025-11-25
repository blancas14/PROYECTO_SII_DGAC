using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ARCHIVO_EXTRANET
    {
        public T_GEND_ARCHIVO_EXTRANET()
        {
        }

        [DataMember]
        public string XID_DET_ARCHIVO_EXTRANET { get; set; }

        [DataMember]
        public string XID_TIPO_ARCHIVO_EXTRANET { get; set; }

    }
}
