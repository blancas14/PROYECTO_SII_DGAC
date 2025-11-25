using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PERMISO_AMBITO_AUT
    {
        public T_GENM_PERMISO_AMBITO_AUT() { }

        [DataMember]
        public string XID_PERMISO_AMBITO_AUT { get; set; }

        [DataMember]
        public string XID_TIPO_AUTORIZACION { get; set; }

        [DataMember]
        public string XID_TIPO_AMBITO { get; set; }

        [DataMember]
        public string DESC_AMBITO { get; set; }

        [DataMember]
        public string DESC_TIPO_AUTORIZACION { get; set; }

        [DataMember]
        public string DESC_ACTIVIDAD { get; set; }
    }
}
