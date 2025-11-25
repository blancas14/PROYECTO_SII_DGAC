using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;


namespace Entidades
{
    public partial class T_GEND_ADJUNTO_INFRACCION
    {
        public T_GEND_ADJUNTO_INFRACCION()
        {}

        [DataMember]
        public string XID_ADJUNTO { get; set; }

        [DataMember]
        public string XID_DETALLE_INFRACCION { get; set; }

        [DataMember]
        public string XID_INFRACCION { get; set; }

        [DataMember]
        public string STR_FEC_REG { get; set; }
    }
}
