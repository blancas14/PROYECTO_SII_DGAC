using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_NUMERO_RAP
    {
        public T_MAE_NUMERO_RAP() { }

        [DataMember]
        public string XID_NUMERO_RAP { get; set; }
    }
}
