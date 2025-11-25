using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_HABILITACION_EPT
    {
        [DataMember]
        public string XID_HABILITACION_EPT { get; set; }
        [DataMember]
        public string XID_RAP_CERTI_OFI { get; set; }
    }
}
