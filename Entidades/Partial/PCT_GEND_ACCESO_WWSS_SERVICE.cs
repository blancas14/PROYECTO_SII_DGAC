using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ACCESO_WWSS_SERVICE 
    {
        [DataMember]
        public string XID_DACCESO_WWSS_SERVICE { get; set; }

        [DataMember]
        public string XID_ACCESO_WWSS_SERVICE { get; set; }

        [DataMember]
        public string XID_WWSS_SERVICE { get; set; }

        [DataMember]
        public string DESC_SERVICE { get; set; }

        [DataMember]
        public string XDESC_SERVICE { get; set; }
    }
}
