using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_RESPONSABLE_INSP_MEDICO
    {
        public T_GEND_RESPONSABLE_INSP_MEDICO() { }

        [DataMember]
        public string XID_RESPONSABLE_INSP_MEDICO { get; set; }

        [DataMember]
        public string XID_INSPECCION_MEDICO { get; set; }

        [DataMember]
        public string XID_TIPO_DOCUMENTO { get; set; }
    }
}
