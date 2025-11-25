using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_CONFLICTO
    {
        public T_MAE_CONFLICTO() { }

        [DataMember]
        public string XID_CONFLICTO { get; set; }
    }
}
