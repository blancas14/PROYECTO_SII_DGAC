using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_INFRACTOR_JIAC
    {
        public T_GEND_INFRACTOR_JIAC()
        { }

        [DataMember]
        public string XID_INFRACTOR_JIAC { get; set; }

        [DataMember]
        public string XID_INFRACCION { get; set; }

        [DataMember]
        public string XID_TIPO_INFRACTOR { get; set; }

        [DataMember]
        public string XID_CATEGORIA_INFRACTOR { get; set; }

        [DataMember]
        public string XID_INFRACTOR { get; set; }

        [DataMember]
        public string XID_TIPO_DOCUMENTO { get; set; }

    }
}
