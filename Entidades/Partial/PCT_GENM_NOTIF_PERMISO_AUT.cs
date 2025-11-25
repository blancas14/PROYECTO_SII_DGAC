using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_NOTIF_PERMISO_AUT
    {
        public T_GENM_NOTIF_PERMISO_AUT() { }

        [DataMember]
        public string XID_NOTIFICACION_PERMISO_AUT { get; set; }
        [DataMember]
        public string XID_PASO_PERMISO_AUT { get; set; }
        [DataMember]
        public string XID_PERMISO_VUELO { get; set; }

    }
}
