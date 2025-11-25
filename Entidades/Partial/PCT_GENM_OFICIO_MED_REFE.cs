using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_OFICIO_MED_REFE
    {
        public T_GENM_OFICIO_MED_REFE() { }

        [DataMember]
        public string XID_OFICIO_MED_REFE { get; set; }

        [DataMember]
        public string XID_OFICIO_MEDICO { get; set; }

    }
}
