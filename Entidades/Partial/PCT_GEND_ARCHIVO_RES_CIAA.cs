using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ARCHIVO_RES_CIAA
    {
        public T_GEND_ARCHIVO_RES_CIAA() { }

        [DataMember]
        public string XID_ARCHIVO_RES_CIAA { get; set; }

        [DataMember]
        public string XID_RESPUESTA_CIAA { get; set; }
    }
}
