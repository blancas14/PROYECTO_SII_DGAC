using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_AVE_OBSERVADA
    {
        public T_MAE_AVE_OBSERVADA()
        {
        }

        [DataMember]
        public string XID_AVE_OBSERVADA { get; set; }
    }
}
