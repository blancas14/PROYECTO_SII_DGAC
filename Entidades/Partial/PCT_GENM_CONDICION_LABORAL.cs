using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CONDICION_LABORAL
    {
        public T_GENM_CONDICION_LABORAL(){}
        [DataMember]
        public string XID_CONDICION_LABORAL { get; set; }
    }
}
