using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_LETRA_RAP
    {
        public T_MAE_LETRA_RAP() { }

        [DataMember]
        public string XID_LETRA_RAP { get; set; }
    }
}
