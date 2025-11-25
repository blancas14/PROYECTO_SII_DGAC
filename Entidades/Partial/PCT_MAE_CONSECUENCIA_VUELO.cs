using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_CONSECUENCIA_VUELO
    {
        public T_MAE_CONSECUENCIA_VUELO() { }

        [DataMember]
        public string XID_CONSECUENCIA_VUELO { get; set; }

        [DataMember]
        public string XID_CONSE_AFECTADA { get; set; }

        [DataMember]
        public string XID_AFECTACION { get; set; }

        [DataMember]
        public string DESC_OTRO { get; set; }
    }
}
