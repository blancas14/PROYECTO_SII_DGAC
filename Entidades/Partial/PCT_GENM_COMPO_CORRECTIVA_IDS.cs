using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_COMPO_CORRECTIVA_IDS
    {
        public T_GENM_COMPO_CORRECTIVA_IDS()
        {
        }

        [DataMember]
        public string XID_COMPO_CORRECTIVA_IDS { get; set; }

        [DataMember]
        public string XID_AERONAVE_IDS { get; set; }

        [DataMember]
        public string XID_COMPONENTE_PARTE_IDS { get; set; }

    }
}
