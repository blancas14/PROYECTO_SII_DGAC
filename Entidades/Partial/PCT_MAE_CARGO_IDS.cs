using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    
    public partial class T_MAE_CARGO_IDS
    {
        public T_MAE_CARGO_IDS() { }

        [DataMember]
        public string XID_CARGO_IDS { get; set; }
    }
}
