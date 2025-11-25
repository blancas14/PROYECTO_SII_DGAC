using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ARCHIVO_IDS
    {
        public T_GEND_ARCHIVO_IDS()
        {

        }

        [DataMember]
        public string XID_ARCHIVO_IDS { get; set; }

        [DataMember]
        public string XID_AERONAVE_IDS { get; set; }

    }
}
