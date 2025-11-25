using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ARCHIVO_OBS_CIAA
    {
        public T_GEND_ARCHIVO_OBS_CIAA() { }

        [DataMember]
        public string XID_ARCHIVO_OBS_CIAA { get; set; }

        [DataMember]
        public string XID_OBSERVACION_CIAA { get; set; }

        [DataMember]
        public string XID_SUCESO_AEREO { get; set; }

    }
}
