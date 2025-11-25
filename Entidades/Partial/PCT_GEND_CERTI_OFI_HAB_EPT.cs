using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_CERTI_OFI_HAB_EPT
    {
        [DataMember]
        public string XID_CERTI_OFI_HAB_EPT { get; set; }
        [DataMember]
        public string XID_CERTIFICACION_OFICIALES { get; set; }
        [DataMember]
        public string XID_HABILITACION_EPT { get; set; }
        [DataMember]
        public string DESC_HABILITACION_EPT { get; set; }
    }
}
