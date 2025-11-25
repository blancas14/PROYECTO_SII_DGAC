using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DIRECCION_MTC
    {
        public T_GENM_DIRECCION_MTC()
        {
        }

        [DataMember]
        public string XDIRECCIONMTC { get; set; }

        [DataMember]
        public string XID_DIRECCION_MTC { get; set; }
    }
}
