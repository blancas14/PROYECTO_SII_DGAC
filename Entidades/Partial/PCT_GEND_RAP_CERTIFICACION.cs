using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_RAP_CERTIFICACION
    {
        public T_GEND_RAP_CERTIFICACION() { }

        [DataMember]
        public string XRAP { get; set; }
        [DataMember]
        public string XCERTIFICACION { get; set; }
    }
}
