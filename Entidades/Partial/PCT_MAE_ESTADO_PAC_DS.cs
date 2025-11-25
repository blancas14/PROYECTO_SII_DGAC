using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class PCT_MAE_ESTADO_PAC_DS
    {
        public PCT_MAE_ESTADO_PAC_DS() { }

        [DataMember]
        public string XID_ESTADO_PAC_DS { get; set; }
    }
}
