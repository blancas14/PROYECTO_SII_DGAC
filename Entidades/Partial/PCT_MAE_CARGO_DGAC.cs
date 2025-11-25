using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_CARGO_DGAC
    {
        public T_MAE_CARGO_DGAC() { }

        [DataMember]
        public string XID_CARGO_DGAC { get; set; }
    }
}
