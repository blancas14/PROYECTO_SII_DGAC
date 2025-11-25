using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_AULA
    {
        public T_GENM_AULA() { }

        [DataMember]
        public string XID_AULA { get; set; }
    }
}
