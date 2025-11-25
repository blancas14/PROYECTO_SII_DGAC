using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_EQUIPO_AVIONICA_PA
    {
        public T_GENM_EQUIPO_AVIONICA_PA() { }

        [DataMember]
        public string XEQUIPO_AVIONICA_PA { get; set; }

        [DataMember]
        public string XAERONAVE_PA { get; set; }

        [DataMember]
        public string XUNIDAD_MEDIDA_VHF { get; set; }

        [DataMember]
        public string XUNIDAD_MEDIDA_HF { get; set; }

        [DataMember]
        public string XUNIDAD_MEDIDA_VOR { get; set; }

        [DataMember]
        public string XUNIDAD_MEDIDA_ADF { get; set; }
    }
}
