using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_RANGO_AVES
    {
        public T_MAE_RANGO_AVES() { }

        [DataMember]
        public string XID_RANGO_AVES { get; set; }
    }
}
