using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_DATOS_UTIL_AERONAVE_PA
    {
        [DataMember]
        public string XDATOS_UTIL_AERONAVE_PA { get; set; }
        [DataMember]
        public string XUTIL_AERONAVE_RAP_PA { get; set; }
        [DataMember]
        public string XDATOS_TEC_AERONAVE_PA { get; set; }
    }
}
