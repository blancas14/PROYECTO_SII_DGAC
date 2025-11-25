using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_COMPONENTE_FALLA_IDS
    {
        public T_GENM_COMPONENTE_FALLA_IDS()
        { }

        [DataMember]
        public string XID_COMPONENTE_FALLA_IDS { get; set; }

        [DataMember]
        public string XID_AERONAVE_IDS { get; set; }

        [DataMember]
        public string XID_COMPONENTE_PARTE_IDS { get; set; }

        [DataMember]
        public string XID_CODIGO_ATA { get; set; }

        [DataMember]
        public string XID_SUB_CODIGO_ATA { get; set; }

        [DataMember]
        public string ITEM { get; set; }

    }
}
