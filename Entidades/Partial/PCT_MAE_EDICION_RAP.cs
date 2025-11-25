using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_EDICION_RAP
    {
        public T_MAE_EDICION_RAP() { }

        [DataMember]
        public string XID_EDICION_RAP { get; set; }
    }
}
