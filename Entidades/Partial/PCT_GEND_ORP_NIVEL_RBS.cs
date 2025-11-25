using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ORP_NIVEL_RBS
    {
        public T_GEND_ORP_NIVEL_RBS()
        {
        }

        [DataMember]
        public string XID_ORP_NIVEL_RBS { get; set; }

        [DataMember]
        public string XID_VIGILANCIA_RBS { get; set; }

        [DataMember]
        public string XID_ORP_RBS { get; set; }

        [DataMember]
        public string XID_NIVEL_ORP_RBS { get; set; }

    }
}
