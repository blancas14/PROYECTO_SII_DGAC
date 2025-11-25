using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_DATOS_UTIL_AERO_INTE_PA
    {
        public T_GEND_DATOS_UTIL_AERO_INTE_PA() { }

        [DataMember]
        public string XID_DATOS_UTIL_AERO_INTE_PA { get; set; }

        [DataMember]
        public string XID_UTIL_AERONAVE_RAP_PA { get; set; }

        [DataMember]
        public string XID_AERONAVE_PA { get; set; }
        
    }
}
