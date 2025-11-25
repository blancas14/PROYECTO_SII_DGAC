using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_PERSONAL_PERMISO_AUT
    {
        [DataMember]
        public string XID_PERSONAL_AEREO { get; set; }

        [DataMember]
        public string XID_PERMISO_VUELO { get; set; }

        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public string XID_TIPO_FUNCION { get; set; }

        [DataMember]
        public string XID_NACIONALIDAD { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string DESC_TIPO_FUNCION { get; set; }

        [DataMember]
        public string DESC_NACIONALIDAD { get; set; }

        [DataMember]
        public string XID_LICENCIA { get; set; }
        
    }
}
