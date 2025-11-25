using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_FACTOR_PS
    {
        public T_MAE_FACTOR_PS()
        {
        }

        [DataMember]
        public string XID_FACTOR_PS { get; set; }
    }
}
