using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_SISTEMA_PROPULSION_PA
    {
        public T_MAE_SISTEMA_PROPULSION_PA() { }

        [DataMember]
        public string XID_SISTEMA_PROPULSION { get; set; }
    }
}
