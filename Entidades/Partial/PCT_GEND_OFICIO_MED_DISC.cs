using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_OFICIO_MED_DISC
    {
        public T_GEND_OFICIO_MED_DISC() { }

        [DataMember]
        public string XID_OFICIO_MED_DISC { get; set; }

        [DataMember]
        public string XID_OFICIO_MEDICO { get; set; }

        [DataMember]
        public string XID_DISCREPANCIA_MEDICO { get; set; }

    }
}
