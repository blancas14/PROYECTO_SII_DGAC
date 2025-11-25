using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_HELICE_AERONAVE_IDS
    {
        public T_GENM_HELICE_AERONAVE_IDS() { }

        [DataMember]
        public string XID_HELICE_AERONAVE_IDS { get; set; }

        [DataMember]
        public string XID_AERONAVE_IDS { get; set; }

        [DataMember]
        public string XID_POSICION_HELICES_PA { get; set; }

        [DataMember]
        public string XID_MODELO_PA { get; set; }

        [DataMember]
        public string XID_FABRICANTE_PA { get; set; }
    }
}
