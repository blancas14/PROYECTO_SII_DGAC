using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_SUCESO_AERONAVE_IDS
    {
        public T_GENM_SUCESO_AERONAVE_IDS(){}

        [DataMember]
        public string XID_SUCESO_AERONAVE_IDS { get; set; }

        [DataMember]
        public string XID_AERONAVE_IDS { get; set; }

        [DataMember]
        public string XID_CAUSA_FALLO_IDS { get; set; }

        [DataMember]
        public string ITEM { get; set; }
    }
}
