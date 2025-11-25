using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_CONDICION_IDS
    {
        public T_MAE_CONDICION_IDS() { }

        [DataMember]
        public string XID_CONDICION_IDS { get; set; }
    }
}
