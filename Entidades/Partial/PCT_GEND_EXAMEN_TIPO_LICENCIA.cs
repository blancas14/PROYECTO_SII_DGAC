using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_EXAMEN_TIPO_LICENCIA
    {
        [DataMember]
        public string XID_EXAMEN_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string XID_EXAMEN_COMLING_PVE { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string DESC_TIPO_LICENCIA { get; set; }
    }
}
