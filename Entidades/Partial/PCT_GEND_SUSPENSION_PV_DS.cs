using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_SUSPENSION_PV_DS
    {
        public T_GEND_SUSPENSION_PV_DS() { }

        [DataMember]
        public string XID_DET_SUSPENSION_PV_DS { get; set; }

        [DataMember]
        public string XID_SUSPENSION_PV_DS { get; set; }

        [DataMember]
        public string XID_HABILITACION { get; set; }
    }
}
