using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_OBSTRUCCION_AUT
    {
        public T_MAE_OBSTRUCCION_AUT() { }

        [DataMember]
        public string XID_OBSTRUCCION_AUT { get; set; }
    }
}
