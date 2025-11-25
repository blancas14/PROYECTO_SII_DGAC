using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_AERONAVE_AFECTADA
    {
        public T_GEND_AERONAVE_AFECTADA()
        {

        }

        [DataMember]
        public string XID_AERONAVE_AFECTADA { get; set; }

        [DataMember]
        public string XID_AFECTACION { get; set; }
    }
}
