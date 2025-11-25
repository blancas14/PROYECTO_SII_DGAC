using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_PERSONAL_INSPECCION
    {
        public T_GEND_PERSONAL_INSPECCION() { }

        [DataMember]
        public string XID_PERSONAL_INSPECCION { get; set; }

        [DataMember]
        public string XID_INSPECCION_LISTA_DSA { get; set; }

        [DataMember]
        public string XID_TIPO_DOCUMENTO { get; set; }
    }
}
