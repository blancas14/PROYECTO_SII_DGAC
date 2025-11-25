using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ADJUNTO_ACCIDENTE
    {
        public T_GEND_ADJUNTO_ACCIDENTE()
        {}

        [DataMember]
        public string XID_ADJUNTO_ACCIDENTE { get; set; }

        [DataMember]
        public string XID_ACCIDENTE_AEREO_PA { get; set; }

        [DataMember]
        public string STR_FEC_REG { get; set; }
    }
}
