using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_MANUAL_DGAC
    {
        public T_GENM_MANUAL_DGAC()
        {
        }

        [DataMember]
        public string XID_MANUAL_DGAC { get; set; }
    }
}
