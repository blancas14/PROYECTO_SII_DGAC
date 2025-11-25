using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_HABILIT_CERTIFICACION
    {
        public T_GEND_HABILIT_CERTIFICACION() { }

        [DataMember]
        public string XHABILITACION { get; set; }
        [DataMember]
        public string XCERTIFICACION { get; set; }
    }
}
