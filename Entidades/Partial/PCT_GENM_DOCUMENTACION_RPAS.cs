using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DOCUMENTACION_RPAS
    {
        public T_GENM_DOCUMENTACION_RPAS() { }

        [DataMember]
        public string XID_DOCUMENTACION { get; set; }
        [DataMember]
        public List<T_GEND_DOCUMENTACION_RPAS> l_GEND_DOCUMENTACION_RPAS { get; set; }
    }
}
