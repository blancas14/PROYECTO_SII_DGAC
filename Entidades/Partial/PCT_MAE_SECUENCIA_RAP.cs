using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_SECUENCIA_RAP
    {
        public T_MAE_SECUENCIA_RAP() { }

        [DataMember]
        public string XID_SECUENCIA_RAP { get; set; }
    }
}
