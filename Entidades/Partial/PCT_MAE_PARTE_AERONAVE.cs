using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_PARTE_AERONAVE
    {
        public T_MAE_PARTE_AERONAVE() { }

        [DataMember]
        public string XID_PARTE_AERONAVE { get; set; }

        [DataMember]
        public string XID_AERONAVE_AFECTADA { get; set; }

        [DataMember]
        public string XID_AFECTACION { get; set; }

        [DataMember]
        public string DESC_OTRA_PARTE{ get; set; }
    }
}
