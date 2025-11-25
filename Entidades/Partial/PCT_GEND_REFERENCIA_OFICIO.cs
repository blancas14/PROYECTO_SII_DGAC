using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_REFERENCIA_OFICIO
    {
        public T_GEND_REFERENCIA_OFICIO()
        {

        }
        [DataMember]
        public string XID_REFERENCIA_OFICIO { get; set; }
               
        [DataMember]
        public string XID_OFICIO_INSPECCION { get; set; }

        [DataMember]
        public string XID_OFICIO_REFERENCIA { get; set; }

        [DataMember]
        public string XID_INSPECCION { get; set; }

    }
}
