using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_EMISION_CARD
    {
        public T_GEND_EMISION_CARD() { }

        [DataMember]
        public string XID_EMISION_CARD { get; set;}

        [DataMember]
        public string XID_LICENCIA { get; set; }

        [DataMember]
        public bool FLG_APTO_BANDEJA_ONLINE { get; set; }

        [DataMember]
        public int ID_PAGO_ONLINE { get; set; }
    }
}
