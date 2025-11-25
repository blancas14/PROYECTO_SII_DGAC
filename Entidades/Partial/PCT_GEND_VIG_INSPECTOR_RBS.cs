using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_VIG_INSPECTOR_RBS
    {
        public T_GEND_VIG_INSPECTOR_RBS() { }

        [DataMember]
        public string XID_VIG_INSPECTOR_RBS { get; set; }

        [DataMember]
        public string XID_VIGILANCIA_RBS { get; set; }

        [DataMember]
        public string XID_INSPECTOR { get; set; }

    }
}
