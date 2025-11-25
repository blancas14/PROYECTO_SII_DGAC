using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_EJECUTOR_PS
    {
        public T_GENM_EJECUTOR_PS()
        {
        }

        [DataMember]
        public string XID_EJECUTOR_PS { get; set; }

        [DataMember]
        public string XID_TIPO_DOCUMENTO { get; set; }

    }
}
