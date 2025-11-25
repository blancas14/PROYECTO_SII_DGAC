using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CERTIFICADO_INSTRUCTOR
    {
        [DataMember]
        public string XID_CERTIFICADO_INSTRUCTOR { get; set; }

        [DataMember]
        public string XID_ACRONIMO { get; set; }

        [DataMember]
        public string XID_MATERIA { get; set; }

        [DataMember]
        public string XID_DIRECTOR { get; set; }

        [DataMember]
        public string XID_CARGO { get; set; }

        [DataMember]
        public string DESC_FECHA_EXPEDICION { get; set; }

        [DataMember]
        public string DESC_FECHA_VENCIMIENTO { get; set; }

        [DataMember]
        public string DESC_MATERIA { get; set; }
        

    }
}
