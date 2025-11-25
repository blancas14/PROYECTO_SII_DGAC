using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{   
    public partial class T_MAE_ZONA_AFECTADA
    {
        public T_MAE_ZONA_AFECTADA() { }

        [DataMember]
        public string XID_ZONA_AFECTADA { get; set; }
    }
}
